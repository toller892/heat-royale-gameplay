using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // Ordered like Tools/face_shapes.py. Only the deformed vertices and
        // normal deltas are on disk. Each outfit shares one set of shapes.
        enum Expression { Blink, Bright, LookLeft, LookRight, Lift, Focus, Smirk, Smile, Strain, Pucker, Open, LookUp, LookDown, CheekLift, Arch, Count }
        readonly float[] weights=new float[(int)Expression.Count];
        readonly float[] rate=new float[(int)Expression.Count];
        float facePhase, breathPhase, previewAge, blinkIn, blinkAge=1, blinkDuration=.2f;
        float fixation, glance, glanceY, lookYaw, lookPitch, lookRoll, lidRest, tension, panting;
        float lastHit, flinchAge=1, interest, interestNext;
        int lastPreview=-1;
        uint faceSeed;
        bool faceReady, firstExpression=true;
        static int faceSequence;

        static Vector3 ReadDelta(BinaryReader input)
            =>new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());

        static void ReadShape(BinaryReader input,Vector3[] positions,Vector3[] normals)
        {
            int count=input.ReadInt32();
            for(int i=0;i<count;i++)
            {
                int index=input.ReadUInt16();
                positions[index]+=ReadDelta(input);
                normals[index]+=ReadDelta(input);
            }
        }

        void InitRhythm()
        {
            facePhase=Mathf.Repeat(++faceSequence*1.618034f,3.73f);
            breathPhase=facePhase;
            faceSeed=unchecked((uint)faceSequence*2654435761u);

            fixation=Vary(.37f,1.75f);
            interest=Vary(.23f,.7f);
            blinkIn=Vary(1.55f,3.32f);
        }
        void InitFace()
        {
            var mesh=skin.mesh;
            if(mesh.blendShapeCount==0)
            {
                var asset=Resources.Load<TextAsset>("Cast/Face"+look);
                if(!asset)return;
                using var r=new BinaryReader(new MemoryStream(asset.bytes));
                Resources.UnloadAsset(asset);
                if(r.ReadInt32()!=0x31454346 || r.ReadInt32()!=mesh.vertexCount ||
                   r.ReadInt32()!=(int)Expression.Count)
                {
                    Debug.LogWarning("Cast facial data needs to be rebaked for runner "+look);
                    return;
                }

                var colors=mesh.colors32;
                var codes=mesh.uv2;
                int inner=r.ReadInt32();
                for(int i=0;i<inner;i++)
                {
                    int j=r.ReadUInt16();
                    // The mouth cavity has a dedicated UV island. The skin
                    // on the outside of the lips retains the artist's texture.
                    colors[j]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
                    codes[j]=new Vector2(4,0);
                }
                var vertices=mesh.vertices;
                var normals=mesh.normals;
                ReadShape(r,vertices,normals);
                mesh.vertices=vertices;
                mesh.normals=normals;
                mesh.colors32=colors;
                mesh.uv2=codes;
                for(int i=0;i<(int)Expression.Count;i++)
                {
                    string label=r.ReadString();
                    System.Array.Clear(vertices,0,vertices.Length);
                    System.Array.Clear(normals,0,normals.Length);
                    ReadShape(r,vertices,normals);
                    mesh.AddBlendShapeFrame(label,100f,vertices,normals,null);
                }
            }
            faceReady=mesh.blendShapeCount==(int)Expression.Count;
            // The first renderer is assigned before the shared mesh acquires
            // its shapes. Refresh its weight table once, without cloning it.
            body.sharedMesh=null;
            body.sharedMesh=mesh;
        }

        // Local timing never consumes gameplay RNG (ammo sites and rival decisions).
        float Vary(float a,float b)
        {
            faceSeed=unchecked(1664525u*faceSeed+1013904223u);
            return Mathf.Lerp(a,b,(faceSeed>>8)*(1f/16777216f));
        }
        static float FaceEase(float lo,float hi,float x)=>Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(lo,hi,x));
        static float Follow(float from,float to,float dt,float seconds)
            =>Mathf.Lerp(from,to,1f-Mathf.Exp(-dt/seconds));

        // Separate attack and release times, with velocity retained through an
        // interrupted action. Eyelids use their own fast asymmetric motion curve.
        void Shape(Expression shape,float target,float dt,float attack=0,float release=0)
        {
            int i=(int)shape;
            float old=weights[i];
            target=Mathf.Clamp01(target);
            float value=attack==0||firstExpression?target:Mathf.SmoothDamp(old,target,ref rate[i],
                target>old?attack:release,Mathf.Infinity,dt);
            if(value<.0007f && target<.0007f)value=0;
            weights[i]=value;
            if(value!=old)body.SetBlendShapeWeight(i,100f*value);
        }

        float Blink(float dt,float hit,float concentrate)
        {
            blinkAge+=dt;flinchAge+=dt;
            // A short hit reflex can interrupt a blink. Rapid fire should never
            // leave the actor squeezing their eyes shut for the whole volley.
            if(hit>lastHit+.1f && flinchAge>.55f)
            {
                flinchAge=0;
                blinkAge=1;blinkIn=Vary(1.52f,3.32f);
            }
            lastHit=hit;
            blinkIn-=dt*(1f-.26f*concentrate);
            if(blinkIn<=0)
            {
                blinkAge=0;
                blinkDuration=Vary(.168f,.224f)*cadence;
                blinkIn=Vary(2.31f,4.01f)*cadence;
            }
            float phase=blinkAge/blinkDuration;
            float normal=FaceEase(0,.34f,phase)*(1-FaceEase(.43f,1,phase));
            float reflex=FaceEase(0,.069f,flinchAge)*(1-FaceEase(.101f,.271f,flinchAge));
            return Mathf.Max(normal,reflex);
        }

        // These intervals describe each character, not the three running clips.
        static readonly float[] Tempos={1.05f,.91f,1.10f,1.14f,.96f,.78f,1.22f,1.24f,.98f,.86f,1.29f,.79f,1.16f,.88f,1.21f,1.15f,1.25f,.87f,1.08f,1.019f,.946f};
        float cadence=>Tempos[identity];
        FaceBeat beat;
        float phraseAge=4, nextPhrase=4, emphasis, eyeXRate,eyeYRate, jawRate, smileRate;
        bool inMenu;
        internal FaceBeat CurrentBeat=>beat;
        internal void Greet()
        {
            lastPreview=-1;
            previewAge=0;
            phraseAge=0;
            nextPhrase=Vary(5.9f,9f)*cadence;
            emphasis=1;
            blinkAge=1;
            blinkIn=Vary(1.68f,3.2f);
        }
        static float Approach(float current,float target,float delta,float onset,float decay)
            =>Follow(current,Mathf.Clamp01(target),delta,target>current?onset:decay);

        void FacePose(float dt,float pace,float dash,float heat,float shot,float sip,Actor actor,bool show,int preview)
        {
            if(dt<=0)return;
            bool changed=lastPreview!=preview||inMenu!=show;
            if(changed)
            {
                previewAge=0;lastPreview=preview;inMenu=show;
                if(preview==5&&phraseAge>0)Greet();
                lastPreview=preview;
                if(preview==3 && show){lastHit=0;flinchAge=1;}
            }
            previewAge+=dt;beat.age+=dt;
            bool award=preview==6,loss=preview==7,active=show&&(preview==0||preview==5);
            phraseAge+=dt;
            if(active&&phraseAge>=nextPhrase)
            {
                phraseAge=0;nextPhrase=Vary(5.45f,9.29f)*cadence;
                emphasis=Vary(.62f,.97f);
            }
            float t=previewAge;
            float hit=preview==3?Mathf.Clamp01(1-t/.4f):(actor?.hit??0);
            float cheer=preview==4?Mathf.Clamp01(1-t/1.57f):(actor?.cheer??0);
            float aim=preview==1?1:(actor?.model.aim01??0);
            float exertion=Mathf.Max(Mathf.Clamp01(pace)*.65f,Mathf.Clamp01(dash*2));
            float goal=FaceEase(55,98,preview==2?96:heat);
            float drink=FaceEase(0,.24f,sip)*(1-FaceEase(.77f,1,sip));
            float action=Mathf.Max(aim,Mathf.Max(.88f*shot,exertion));
            float demand=Mathf.Max(exertion*.75f,goal);
            panting=Approach(panting,demand,dt,.23f,.85f);
            tension=Approach(tension,action,dt,.077f,.27f);
            beat.focus=tension;
            beat.warm=Approach(beat.warm,goal,dt,.19f,.24f);
            beat.hurt=Approach(beat.hurt,FaceEase(.01f,.84f,hit),dt,.042f,.091f);
            beat.sad=Approach(beat.sad,loss?.64f+.36f*Accent(t,.12f,.52f,.83f,2.15f):0,dt,.21f*cadence,.28f);
            float celebration=award?.68f+.32f*Accent(t,.08f,.38f,.71f,1.97f):FaceEase(.01f,.68f,cheer);
            beat.joy=Approach(beat.joy,celebration*(1-beat.hurt),dt,.082f*cadence,.23f);
            float blink=Blink(dt,hit,tension);
            float hurt=beat.hurt,joy=beat.joy,low=beat.sad,warm=beat.warm;
            float calm=(1-hurt)*(1-joy)*(1-drink)*(1-low);
            float atRest=calm*(1-warm)*(1-.96f*tension);
            float phrase=active?emphasis*atRest:0;
            var g=phrase>0?Signature(phraseAge):default;
            // During authored glances, pause wandering. Return to the same viewer
            // before looking away. The eyes travel in ~70 ms, the neck takes longer.
            float wander=active?FaceEase(1.75f,2.55f,phraseAge):1;
            fixation-=dt*wander;
            if(fixation<=0)
            {
                bool away=Mathf.Abs(glance)<.2f;
                glance=away?(Vary(0,1)<.5f?-1:1)*Vary(.35f,.77f):Vary(-.09f,.09f);
                glanceY=away?Vary(-.43f,.59f):Vary(-.12f,.15f);
                fixation=cadence*(away?Vary(.36f,1.15f):Vary(1.21f,2.85f));
            }
            interestNext-=dt;
            if(interestNext<=0)
            {
                interestNext=cadence*Vary(1.23f,2.76f);
                interest=interest>.5f?Vary(.09f,.42f):Vary(.63f,.97f);
            }
            float turn=show?0:Mathf.Clamp((actor?.yawRate??0)/310f,-1,1);
            float roaming=wander*(show?1:.55f)*(1-tension)*calm;
            float focus=glance*roaming+g.x*phrase+.44f*turn*(1-.8f*aim);
            float gaze=focus-.06f*lookYaw;
            float altitude=glanceY*roaming+g.y*phrase-.75f*low+.24f*joy-.34f*warm;
            beat.gazeX=Mathf.SmoothDamp(beat.gazeX,Mathf.Clamp(gaze,-1,1),ref eyeXRate,.046f,Mathf.Infinity,dt);
            beat.gazeY=Mathf.SmoothDamp(beat.gazeY,Mathf.Clamp(altitude,-1,1),ref eyeYRate,.064f,Mathf.Infinity,dt);
            breathPhase=Mathf.Repeat(breathPhase+dt*((1.37f+.16f*facePhase)/cadence+3.45f*panting),Mathf.PI*2);
            float breath=beat.breath=.5f-.5f*Mathf.Cos(breathPhase);
            float laugh=joy*(award?.41f+.59f*Accent(t,.12f,.42f,.56f,1.16f):1-.38f*FaceEase(.2f,.53f,1-cheer));
            float brow=atRest*interest;
            bool rio=identity==0,suri=identity==1,kai=identity==2;
            float strength=identity==11||identity==17?.28f:identity==7||identity==12?.065f:.17f;
            float resting=rio?.35f:suri?.43f:kai?.115f:strength;
            float side=rio?.36f:kai?-.24f:identity==3?.33f:identity==4?-.13f:.08f;
            float up=g.lift*phrase+.51f*joy+.22f*drink+warm*(.25f+.2f*breath)+.31f*low+(suri?.43f:rio?.23f:.15f)*brow;
            beat.lift=Approach(beat.lift,up,dt,.096f,.205f);
            beat.slant=Follow(beat.slant,Mathf.Clamp(side*(brow+(rio?1.53f:kai?1.22f:.67f)*joy)+g.slant*phrase,-1,1),dt,.076f);
            float lid=.085f*idleHeat22+.125f*sweep22+.067f*panting+.19f*tension+.13f*drink+.14f*joy+.16f*warm+.19f*hurt+.32f*low+g.lids*phrase;
            lidRest=Approach(lidRest,lid,dt,.085f,.148f);
            beat.squint=lidRest;beat.blink=blink;
            float closed=Mathf.Lerp(lidRest,1,blink);
            beat.bright=Approach(beat.bright,(suri?.6f:rio?.32f:kai?.22f:.17f)*(1-.8f*tension)*(1-.75f*warm)*(1-low)
                +g.eyes*phrase+.37f*joy,dt,.083f,.24f);
            // Do not let all victories resolve into a held teeth-baring grin.
            // Kai gives a short acknowledgment, Rio keeps his half-smile,
            // Suri has a second little laugh after the first breath out.
            float smile=(.121f*idleHeat22-.047f*sweep22)+joy+atRest*resting*(.31f+.69f*interest)+g.smile*phrase;
            float pant=(.067f*idleHeat22+.188f*inhale22)+panting*(.12f+.28f*breath)+warm*(kai?.22f:.16f);
            float part=(suri?.115f:rio?.14f:.055f)*atRest*FaceEase(.52f,.95f,interest)*breath;
            float jaw=laugh*(suri?.74f:rio?.48f:kai?.32f:.65f)+.27f*hurt+.27f*low*breath+
                calm*(pant+part+.061f*shot)+g.part*phrase;
            if(identity==Roster.Summer) {
                float ease=(1-.92f*low)*(1-.81f*hurt)*(1-.88f*tension)*(1-.53f*warm);
                smile=ease*(.32f+.039f*breath+.045f*brow+g.smile*phrase+.38f*joy);
                jaw=.48f*pant+.17f*hurt+.22f*joy*(.55f+.45f*breath);
                beat.squint=Mathf.Min(.25f,lidRest*.46f);
            } else if(identity==Roster.Ken) {
                // A small closed-lip smile eases out as concentration takes over.
                // Keep cheek movement independent from eye aperture.
                float ease=Mathf.Clamp01(1f-.77f*hurt-.72f*low-.38f*tension-.24f*warm);
                smile=Mathf.Clamp(.293f+.036f*breath+.051f*brow+g.smile*phrase+.073f*joy,.29f,.418f)*ease;
                jaw=.18f*panting*breath+.09f*hurt;
                beat.squint=0;
            } else if(identity==Roster.Bran) {
                float relax=(1-.85f*low)*(1-.78f*hurt)*(1-.62f*tension)*(1-.58f*warm);
                smile=relax*(.225f+.044f*breath+.064f*brow+g.smile*phrase+.39f*joy);
                jaw=.64f*pant+.17f*hurt+.13f*joy*breath;
                beat.squint=Mathf.Min(.28f,lidRest*.49f);
            } else if(rio) {
                jaw*=1-.36f*joy;
            } else if(kai) {
                jaw*=1-.68f*joy;
                smile*=1-.37f*joy*FaceEase(.38f,.83f,1-cheer);
            } else if(suri) {
                float chuckle=Accent(1-cheer,.09f,.23f,.26f,.42f)+.58f*Accent(1-cheer,.36f,.47f,.51f,.66f);
                jaw*=1+joy*(.42f*chuckle-.37f);
            }
            beat.smile=Mathf.SmoothDamp(beat.smile,Mathf.Clamp01(smile),ref smileRate,
                joy>.18f?.116f:hit>.1f?.085f:.214f*cadence,Mathf.Infinity,dt);
            beat.open=Mathf.SmoothDamp(beat.open,Mathf.Clamp01(jaw),ref jawRate,.124f*cadence,Mathf.Infinity,dt);
            if(faceReady)
            {
                Shape(Expression.LookLeft,-beat.gazeX,dt);
                Shape(Expression.LookRight,beat.gazeX,dt);
                Shape(Expression.LookUp,beat.gazeY*(1-blink),dt);
                Shape(Expression.LookDown,-beat.gazeY*(1-blink),dt);
                Shape(Expression.CheekLift,beat.smile*(1-closed)*(suri?.93f:rio?.61f:.44f),dt,.086f,.18f);
                Shape(Expression.Arch,Mathf.Abs(beat.slant)*.73f+(kai?.35f*beat.focus:.12f*joy),dt,.087f,.204f);
                Shape(Expression.Blink,closed,dt);
                Shape(Expression.Bright,beat.bright*(1-closed)*(1-closed),dt);
                Shape(Expression.Lift,beat.lift,dt);
                Shape(Expression.Focus,.76f*hurt+.78f*tension*calm+(kai?.28f:.052f)*(1-joy)+.38f*low,dt,.082f,.19f);
                Shape(Expression.Smirk,Mathf.Abs(beat.slant)*(suri?.62f:.94f),dt,.106f,.157f);
                Shape(Expression.Smile,beat.smile,dt);
                Shape(Expression.Strain,.73f*hurt+warm*(kai?.52f:.42f)*calm*(.7f+.3f*breath)+.66f*low,dt,.088f,.116f);
                Shape(Expression.Pucker,.84f*drink+calm*.19f*panting*(1-breath)+.19f*low,dt,.092f,.124f);
                Shape(Expression.Open,beat.open,dt);
            }
            else Perform(beat);
            // Aiming always wins over incidental glances. Avoid adding a second
            // head impulse during a physical hit in a match.
            float recoil=show?Accent(flinchAge,0,.115f,.13f,.45f):0;
            // The long exhale after a loss has its own timing, decoupled from
            // the podium bow. It also lets the eyes drop before the chin.
            float exhale=loss?Accent(t,.17f,.63f*cadence,.96f,1.82f):0;
            float tilt=show?-2.9f*glanceY*roaming+g.nod*phrase+low*(2.1f+exhale*4.2f):0;
            float sign=identity%2==0?-1:1;
            float accent=(rio?-2.3f:kai?2.4f:suri?-1.2f:identity==4?3.14f:identity==11?-3.85f:0)*joy;
            float chin=tilt+5*recoil-(2.2f+identity%4)*laugh+1.68f*tension+
                       (.43f+1.8f*panting)*(breath-.5f)+warm*(show?3.85f:1.21f);
            lookYaw=Follow(lookYaw,focus*(show?6.35f:3.2f)+sign*recoil*4,dt,.152f*cadence);
            lookPitch=Follow(lookPitch,chin,dt,.116f*cadence);
            lookRoll=Follow(lookRoll,g.tilt*phrase+accent+sign*((studio!=null?.28f:1.5f)*brow+(1.6f+identity%3)*joy-2.48f*recoil),dt,.166f*cadence);
            firstExpression=false;
        }
    }
}
