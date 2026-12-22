using UnityEngine;
using ViewHand = HeatRoyale.CastRig.ViewHand;
using HoldPose = HeatRoyale.CastRig.ViewHand.Grip;

namespace HeatRoyale
{
    /// <summary>
    /// Skinned runners and a dedicated first-person rig. The
    /// caller owns Root and controls visibility, layers, yaw and world position.
    /// </summary>
    public sealed partial class HeroModel
    {
        public Transform Root { get; }
        readonly bool firstPerson;
        readonly int variant;
        readonly Camera handLens, worldLens;
        readonly Renderer[] shell=new Renderer[5];
        bool powered;
        readonly MaterialPropertyBlock discharge=new MaterialPropertyBlock();
        readonly Transform chest, gun, drink;
        readonly Transform[] items=new Transform[5], flashes=new Transform[4];
        readonly ViewHand leftHand,rightHand;
        readonly Renderer[] tintable;
        readonly MaterialPropertyBlock heatTint = new MaterialPropertyBlock();
        static readonly int ColorId = Shader.PropertyToID("_Color");
        bool wasHot, equipped;
        float equip, stride, lean, pitchVelocity, lastPitch;


        // Slots 1–3 are interchangeable. Slot 4 holds the quick toss.
        readonly int[] propId=new int[5],propRank=new int[5];
        readonly ArsenalArt.Form[] forms=new ArsenalArt.Form[5];
        int Style=>Arsenal.Style(propId[weapon]);
        public void SetArsenal(int slot,int id,int rank)
        {
            if(slot<=0||slot>4||id<=0||(propId[slot]==id&&propRank[slot]==rank))return;
            bool first=items[slot]==null;
            bool changed=first||Arsenal.IsMelee(id)!=Arsenal.IsMelee(propId[slot])||Arsenal.Style(id)!=Arsenal.Style(propId[slot]);
            propId[slot]=id;propRank[slot]=rank;
            if(first)
            {
                items[slot]=ArsenalArt.Spawn(gun,id,rank);
                shell[slot]=items[slot].GetComponent<MeshRenderer>();
                if(firstPerson)
                {
                    shell[slot].shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    shell[slot].receiveShadows=false;
                }
                Show(items[slot],slot==weapon);
            }
            forms[slot]=first?ArsenalArt.Shape(id,rank):ArsenalArt.Assign(items[slot],id,rank);
            shell[slot].SetPropertyBlock(null);
            if(firstPerson&&slot!=4)FitInstrument(slot,id);
            if(slot==4)return;
            if(changed)
            {
                if(flashes[slot])
                {
                    Show(flashes[slot],false);
                    Object.Destroy(flashes[slot].gameObject);
                }
                flashes[slot]=Arsenal.IsMelee(id)?Art.Group(items[slot],"Keris tip"):FireBurst(items[slot],Arsenal.Style(id),firstPerson);
                Art.Layer(flashes[slot],gun.gameObject.layer);
            }
            var flare=flashes[slot];
            Show(flare,false);
            flare.localPosition=id==21?Port19(slot,true):forms[slot].tip;
            if(Arsenal.IsMelee(id))
            {
                if(braces[slot])Show(braces[slot],false);
                return;
            }
            if(rank>1)
            {
                if(flare.childCount==0)
                {
                    var ring=HeroSculpt.Part(flare,"Grade corona",b=>
                    {
                        Hoop(b,0xffffff,-.063f,.245f,.021f);
                        for(int j=0;j<8;j++)
                        {
                            float angle=Tau*j/8;
                            var a=V(Mathf.Cos(angle),Mathf.Sin(angle),0);
                            b.Rod(0xffffff,a*.235f-Vector3.forward*.061f,a*.4f-Vector3.forward*.013f,.031f,0,6);
                        }
                    },firstPerson);
                    ring.gameObject.layer=gun.gameObject.layer;
                    ring.GetComponent<MeshRenderer>().sharedMaterial=Art.Flat;
                }
                var corona=flare.GetChild(0);
                Show(corona,true);
                var tint=new MaterialPropertyBlock();
                tint.SetColor(ColorId,Arsenal.IsMythic(id)?Art.Tint(Arsenal.Get(id).color):Arsenal.Tint(rank));
                corona.GetComponent<MeshRenderer>().SetPropertyBlock(tint);
            }
            else if(flare.childCount>0)Show(flare.GetChild(0),false);
        }
        int weapon=1, requested=1;
        float previousShot, throwTime=1, focus, quickLob;
        public float aim01;
        public void Equip(int weapon)
        {
            requested=Mathf.Clamp(weapon,0,4);
            if(requested==0)quickLob=0;
            if(requested==0||!Arsenal.IsMelee(propId[requested]))cutAge19=2;
        }

        /// <summary>Temporarily show the throwing hand without changing the selected inventory slot.</summary>
        public void QuickLob() => quickLob=.245f;

        public HeroModel(Transform parent, int variant, bool firstPerson)
        {
            this.firstPerson = firstPerson;
            if(firstPerson)
            {
                handLens=parent.GetComponent<Camera>();
                worldLens=parent.parent ? parent.parent.GetComponent<Camera>() : null;
                if(!worldLens)worldLens=Camera.main;
            }
            Look=variant;this.variant=Roster.Motions[Look];
            Root = Art.Group(parent,firstPerson ? "POV • arms" : "Runner • " + this.variant);
            chest=Root;
            if(!firstPerson)runner=new CastRig(Root,Look);
            else
            {
                leftHand=new ViewHand(chest,this.variant,-1,Look);
                rightHand=new ViewHand(chest,this.variant,1,Look);
            }
            tintable=Root.GetComponentsInChildren<Renderer>(true);
            // Build props before the caller assigns camera layers.
            gun=Art.Group(chest,"Carry");
            CreateMagazine();
            for (int k=1;k<=4;k++)SetArsenal(k,k+80,1);
            if(!firstPerson)
            {
                drink=Art.Group(chest,"Iced lime");
                Soda(drink,false);
                Pose(0,0,0,false,0,0,0,0,36.5f);
                return;
            }
            drink=Art.Group(chest,"Refresh");
            var soda=Soda(drink,firstPerson);
            soda.localScale=Vector3.one*0.858f;
            soda.localPosition=V(0.154f,0.221f,0.15f);
            Pose(0,0,0,false,0,0,0,0,36.5f);
        }

        static void Show(Transform t,bool on)
        {
            if (t.gameObject.activeSelf!=on) t.gameObject.SetActive(on);
        }

        static float Smooth(float a,float b,float t) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));

        // A dedicated broadside carry for the menu. In live play the same
        // foregrip and trigger are pinned to the direction of aim instead.
        public void Present(float time,float dt,int showing=1)
        {
            if (firstPerson) return;
            Equip(showing);
            quickLob=0;
            RunPose(time,dt,0,true,0,0,0,0,36.5f,true);
        }

        /// <summary>shot/sip/dash start at 1 and decay to 0. Positive pitch aims up.</summary>
        public void Pose(float time,float dt,float move01,bool armed,float shot01,float sip01,float dash01,
                         float pitchDegrees,float celsius)
        {
            if(!firstPerson)
            {
                RunPose(time,dt,move01,armed,shot01,sip01,dash01,pitchDegrees,celsius,false);
                return;
            }
            armed &= requested!=0;
            // Fire runs before Pose. Preserve the emission point for that
            // one frame even if the player started aiming while firing.
            bool release=armed && shot01>=.999f && requested<4 && quickLob<=0 && !Arsenal.IsMelee(propId[requested]);
            Vector3 emission=release ? ModelTip() : default;
            if(armed) SelectWeapon(quickLob>0f ? 4 : requested);
            quickLob=Mathf.Max(0,quickLob-dt);
            BladeTick19(dt,armed);
            float motion=owner!=null&&!owner.grounded?0:Mathf.Clamp01(move01);
            float phase=time*2.42f+variant*1.19f;
            // Exertion adds a second breath, without a phase jump at 60°C.
            phase+=.27f*Smooth(58,96,celsius)*Mathf.Sin(time*3.32f);
            float breath=Mathf.Sin(phase);
            stride=owner==null?Mathf.Repeat(stride+dt*motion*10.35f,Mathf.PI*2)
                :owner.model.StridePhase*(Mathf.PI*2);
            float walk=Mathf.Sin(stride)*motion;
            float lift=motion*(.5f-.5f*Mathf.Cos(2*stride-.42f));
            float shot=armed ? Mathf.Clamp01(shot01) : 0f;
            // Discharge at the settled muzzle. The stock starts moving after
            // the tracer was emitted, peaks ~26ms later and springs back.
            float recoil=GunImpulse(shot);
            float swing=Mathf.Clamp01(dash01);
            lean=Mathf.Lerp(lean,swing>0f ? Mathf.Max(0.56f,swing) : 0f,1f-Mathf.Exp(-27f*dt));
            if (armed!=equipped)
            {
                equipped=armed;
                equip=0f;
                previousShot=0;
                throwTime=1;
            }
            if (armed) equip=shot>0f ? 1f : Mathf.Min(1f,equip+dt*(Style==2?3.44f:Style==3?3.86f:4.39f));
            float draw=armed ? Smooth(0.13f,0.89f,equip) : 0f;
            bool hasGun=armed && equip>0.12f;
            bool cooling=sip01>0f;
            float elapsed=1f-Mathf.Clamp01(sip01);
            float raise=Smooth(0f,0.27f,elapsed)*(1f-Smooth(0.734f,1f,elapsed));
            float tip=Smooth(0.18f,0.43f,elapsed)*(1f-Smooth(0.57f,0.771f,elapsed));
            focus=hasGun?(1f-lean)*(1f-raise)*Smooth(0,1,aim01)*draw:0f;
            if(owner!=null)focus*=1-owner.wallFold;
            Show(gun,hasGun);
            Show(drink,cooling);
            if(hasGun) AnimateWeapon(time,dt,shot,recoil,celsius);
            previousShot=shot;

            recoil*=1f-.51f*focus;
            if(firstPerson)
            {
                float delta=dt>0?Mathf.Clamp((pitchDegrees-lastPitch)/dt*.008f,-1,1):0;
                pitchVelocity=Mathf.Lerp(pitchVelocity,delta,1f-Mathf.Exp(-10f*dt));
                ArmsPose(time,breath,walk,lift,hasGun,draw,recoil,raise,tip);
            }
            CarrySpring(dt);
            if(hasGun&&weapon<4&&!Keris19)FoldBarrel();
            Cycle(hasGun&&weapon<4&&!Keris19);
            if(release)gun.position+=emission-flashes[weapon].position;
            if(hasGun&&Holding10>0){PoseInspect10(default);PropSpin10();}
            Grips(hasGun,cooling,shot,recoil,tip,breath,raise);
            WipeBrow22(time,dt,celsius);
            lastPitch=pitchDegrees;
            float heat=Smooth(51f,100f,celsius);
            if (heat>0 || wasHot)
            {
                bool hot=heat>0;
                float warning=heat*(0.85f+0.15f*Mathf.Sin(time*10.5f));
                heatTint.SetColor(ColorId,new Color(1f+0.31f*warning,1f-0.265f*warning,1f-0.285f*warning,1f));
                foreach (var r in tintable)r.SetPropertyBlock(hot ? heatTint : null);
                wasHot=hot;
            }
        }

        void SelectWeapon(int next)
        {
            if(weapon==next)return;
            shell[weapon].SetPropertyBlock(null);
            powered=false;
            Show(items[weapon],false);
            weapon=next;
            Show(items[weapon],true);
            equip=equipped ? .121f : 0f;
            previousShot=0;
            throwTime=1;
        }

        void AnimateWeapon(float time,float dt,float shot,float kick,float heat)
        {
            bool wasPowered=powered;
            powered=heat>=80;
            float glowLevel=powered?(heat>=90?1:.58f)*(.85f+.15f*Mathf.Sin(11*time)):0;
            discharge.SetFloat("_Charge",glowLevel);
            discharge.SetColor(ColorId,Color.white);
            if(weapon==4)
            {
                if(powered || wasPowered)shell[4].SetPropertyBlock(powered?discharge:null);
                // Release before the forward stroke ends. The same hand then
                // comes back up with a fresh fruit from below the frame.
                throwTime=shot>previousShot+.001f ? 0f : Mathf.Min(1f,throwTime+dt);
                Show(items[4],throwTime<.05f || throwTime>.243f);
                return;
            }
            if(firstPerson&&rotors[weapon])
            {
                int id=propId[weapon];
                if(id==81)
                    rotors[weapon].localRotation=Quaternion.Euler(0,0,62f-125f*Smooth(36,100,heat)-26f*kick);
                else
                {
                    float speed=id==82?-167f:29f;
                    rotorAngle=(rotorAngle+dt*speed*(1+shot*7.5f+focus))%360;
                    rotors[weapon].localRotation=Quaternion.Euler(0,0,rotorAngle);
                }
            }
            var burst=flashes[weapon];
            bool flare=shot>.21f&&!Keris19;
            bool lit=burst.gameObject.activeSelf;
            Show(burst,flare);
            if(flare)
            {
                // Short, wide, open-centered color accents. The view weapon
                // contracts vertically near the sight line. World guns get
                // a stronger silhouette for nearby opponents.
                float strength=Smooth(.21f,.82f,shot);
                float width=(firstPerson?.83f:1.04f)*(.71f+.29f*strength)*(.76f+.068f*propRank[weapon]);
                float height=width*(firstPerson?1f-.34f*focus:1f);
                if(firstPerson)width*=1f+.31f*focus;
                if(Style==2)
                {
                    burst.localScale=V(1.29f*width,.79f*height,.72f+.77f*(1f-shot));
                    burst.localRotation=Quaternion.Euler(0,0,6f*(1f-shot));
                }
                else
                {
                    burst.localScale=V(width,height,.92f*width);
                    burst.localRotation=Quaternion.Euler(0,0,(1f-shot)*(Style==1?57f:-41f));
                }
                float glow=shot*shot;
                discharge.SetColor(ColorId,Style==1 ? new Color(1f+.35f*glow,1f+.74f*glow,1f+.12f*glow,1f)
                                         : Style==2 ? new Color(1f+.19f*glow,1f+.46f*glow,1f+.74f*glow,1f)
                                         : new Color(1f+.51f*glow,1f+.49f*glow,1f+.34f*glow,1f));
                shell[weapon].SetPropertyBlock(discharge);
            }
            else if(powered || wasPowered || lit)shell[weapon].SetPropertyBlock(powered?discharge:null);
        }

        // HR-021 is two staggered pistols on one mesh. The packed tip is
        // their shared centre. Apply the authored bore offsets in art units
        // before the hand rig applies its pose, scale and FOV projection.
        Vector3 Port19(int slot,bool right)=>forms[slot].tip+
            (right?V(.54f,-.41f,-.628f):V(-.54f,0,0))*(.338f/1.12f);
        internal void SelectPort19(bool right)
        {
            int slot=owner!=null?owner.weapon:requested>0?requested:weapon;
            if(slot>0&&propId[slot]==21&&flashes[slot])
                flashes[slot].localPosition=Port19(slot,right);
        }

        /// <summary>Visual origin of the outgoing shot. The overlay and
        /// world have different FOVs but share normalized screen coordinates.
        /// Read after Equip, before the recoil Pose. No camera search per shot.</summary>
        public Vector3 Muzzle
        {
            get
            {
                Vector3 tip=ModelTip();
                if(!firstPerson || !handLens || !worldLens)return tip;
                Vector3 uv=handLens.WorldToViewportPoint(tip);
                uv.z=.65f;
                return worldLens.ViewportToWorldPoint(uv);
            }
        }

        Vector3 ModelTip()
        {
            int kind=requested>0 ? requested : weapon;
            if(kind==4)return items[4].position;
            if(Arsenal.IsMelee(propId[kind]))return items[kind].TransformPoint(forms[kind].tip);
            if(!firstPerson)
            {
                if(kind==weapon&&gun.gameObject.activeSelf)return flashes[kind].position;
                // A new pickup can fire before the first draw animation.
                var q=Quaternion.Euler(-Mathf.Clamp(lastPitch,-52,56),-4,0);
                var seat=V(.143f,variant==1?1.323f:1.357f,.023f);
                return Root.TransformPoint(seat+q*(V(0,0,.286f)+flashes[kind].localPosition*(Arsenal.Style(propId[kind])==2?.467f:.487f)*(variant==1?.94f:1)));
            }
            if(kind==weapon && equipped && equip>=.89f)return flashes[kind].position;
            // Firing on the pickup frame skips the remainder of the draw.
            // Evaluate that same ready pose with the incoming gun's offset.
            HeldGun(kind,Mathf.Clamp01(aim01)*(1-lean),Mathf.Clamp(lastPitch,-36,31),
                0,0,0,0,0,0,0,out var pos,out var rot,out var scale);
            return chest.TransformPoint(pos+rot*(flashes[kind].localPosition*scale));
        }

        void ApplyGun(Vector3 gunPosition,Quaternion gunRotation,float gunSize)
        {
            gun.localScale=Vector3.one*gunSize;
            gun.localPosition=gunPosition;
            gun.localRotation=gunRotation;
        }

        void HeldGun(int kind,float ads,float aim,float breath,float step,float sway,float bob,
                     float settle,float dip,float recoil,out Vector3 position,out Quaternion rotation,out float scale)
        {
            if(firstPerson)
            {
                float steady=1f-.92f*ads;
                int pose=Arsenal.Style(propId[kind]);
                bool air=pose==2,lens=pose==3;
                // ADS translates the whole grip, never the barrel alone. The
                // sights stay below the crosshair even at maximum recoil.
                float depth=air?1.452f:lens?1.401f:1.384f;
                float rest=air?-.464f:lens?-.425f:-.422f;
                float sight=air?-.398f:lens?-.364f:-.407f;
                float roll=air?-4.4f:lens?5.2f:2.8f;
                float inset=air?.742f:lens?.706f:.718f;
                scale=air?.791f:lens?.83f:.843f;
                // The stock tucks into the right shoulder on the way up,
                // then the sight settles onto the centre line. Small, heavy
                // and long weapons have different recoil centres and throws.
                float path=ads*(1-ads);
                position=V(Mathf.Lerp(inset,.006f,ads)+sway+.082f*lean+.093f*path,
                    Mathf.Lerp(rest,sight,ads)+bob+settle-.118f*lean-.604f*dip-.18f*path,
                    depth-.10f*ads-.07f*path);
                rotation=Quaternion.Euler(Mathf.Lerp(air?-8.4f:lens?-10.2f:-8.6f,-2.4f,ads)
                        +19.5f*dip+10.6f*lean+step*.55f*steady,
                    Mathf.Lerp(air?-20f:lens?-20.8f:-19.6f,-.55f,ads)-1.22f*step*steady,
                    roll*(1f-ads)+step*1.85f*steady+11f*lean-20f*dip-25*path);
                var anchor=V(.036f,-.118f,-.203f)*scale;
                var torque=Quaternion.Euler(-(air?5f:lens?4.6f:5.3f)*recoil,
                    (air?-.58f:lens?.18f:.31f)*recoil,(air?-3f:lens?2f:1.3f)*recoil);
                position+=rotation*(anchor-torque*anchor-Vector3.forward*((air?.09f:lens?.075f:.077f)*recoil));
                rotation*=torque;
            }
            else
            {
                scale=(kind==2?.65f:.691f);
                position=V(.205f+.079f*lean-.044f*ads,
                    1.035f+aim*.002f+.011f*breath-.29f*dip-.094f*lean+.054f*ads,
                    .428f-.067f*recoil+.047f*ads);
                rotation=Quaternion.Euler(-aim-6.1f*recoil+23f*dip+20f*lean,-3f+2f*ads,1.1f*breath);
            }
        }

        void ArmsPose(float time,float breath,float step,float lift,bool armed,float draw,float recoil,float raise,float tip)
        {
            const float size=0.868f;
            bool bomb=armed && weapon==4;
            float steady=1f-.91f*focus;
            float sway=(.024f*step+.009f*Mathf.Sin(time*1.83f))*steady;
            float bob=(.011f*breath+.026f*lift-.018f*pitchVelocity)*steady;
            float lob=Smooth(0,.096f,throwTime)*(1f-Smooth(.114f,.254f,throwTime));
            // A loose lead hand sits slightly forward. The trailing wrist
            // rolls in and drops back. Running drives each elbow in opposition.
            for(int s=-1;s<=1;s+=2)
            {
                if(armed&&(!bomb||s==1))continue;
                bool left=s<0;
                float stride=s*step;
                float lead=left ? 1 : 0;
                float aspect=Mathf.Clamp(handLens.aspect/1.6f,.77f,1.33f);
                float point=bomb ? focus*(1f-lob) : 0;
                float drop=equipped&&!armed?Smooth(0,.12f,equip):0;
                var wrist=V(s*(.258f+.012f*lead+.012f*lean)*aspect+sway*.27f+.043f*point,
                    -.132f+.003f*lead+bob*.27f+.016f*stride-.017f*lean-.14f*drop-.035f*lob,
                    .399f+.013f*lead+.035f*stride+.04f*point);
                float yaw=-s*((left?28f:33f)+3f*stride);
                float roll=(left?-43f:56f)-s*(2.6f*breath-6f*lean);
                var arm=Quaternion.Euler(-23f-5*stride,yaw-7*s,roll);
                var fingers=Quaternion.Euler(-16f-4.1f*stride+1.8f*breath-6f*point,yaw,roll);
                (left?leftHand:rightHand).Ready(wrist,variant==1?.74f:.66f,arm,fingers,
                    .014f*breath+.027f*stride+.23f*lean+(left?-.017f:.659f)-.065f*point);
            }

            float dip=1f-draw;
            float settle=.027f*Mathf.Sin(Mathf.PI*Smooth(.58f,1f,equip));
            if(bomb)
            {
                float reload=Smooth(.095f,.219f,throwTime)*(1f-Smooth(.243f,.427f,throwTime));
                float snap=Mathf.Sin(Mathf.PI*Smooth(.332f,.475f,throwTime));
                gun.localScale=Vector3.one*(.884f+.051f*focus-.088f*reload);
                gun.localPosition=V(.514f+sway+.11f*lean-.291f*lob+.126f*reload-.013f*focus,
                      -.242f+bob+.099f*focus+.143f*lob+settle-.144f*lean-.69f*dip-.602f*reload+.043f*snap,
                      1.203f-.115f*focus+.478f*lob-.15f*reload);
                gun.localRotation=Quaternion.Euler(-6.4f+25f*lob+11f*dip-13f*focus,
                      -9.5f-3.8f*step-8f*lob,4.4f+4.7f*step+15f*focus-27f*lob-17f*reload);

            }
            else if(armed&&Keris19)ViewBlade19(step,sway,bob,settle,dip);
            else if(armed)
            {
                HeldGun(weapon,focus,0,breath,step,sway,bob,settle,dip,recoil,
                        out var pos,out var rotation,out var scale);
                ApplyGun(pos,rotation,scale);
            }
            drink.localScale=Vector3.one*size;
            drink.localPosition=V(-0.693f+0.15f*raise,-1.17f+0.708f*raise,1.227f-0.126f*raise);
            drink.localRotation=Quaternion.Euler(-8f-34f*tip,-6f,-17f*tip);
        }

        void Grips(bool armed,bool cooling,float shot,float kick,float tip,float breath,float raise)
        {
            // Gun/prop frames use their original art scale. Match wrist width
            // across the two base skeletons and leave the sight line clear.
            float size=variant==1?1.92f:1.65f;
            if(armed&&Keris19)ViewHilt19();
            else if(armed&&weapon==4)
            {
                float open=Smooth(0,.09f,throwTime)*(1-Smooth(.16f,.36f,throwTime));
                open=Mathf.Max(open,Holding10*gesture.open);
                var mount=PropMount10(V(.217f,-.162f,-.227f));
                rightHand.Set(gun,mount,size*1.21f,
                    ArmSeat10(mount,Quaternion.Euler(-38,-37,-97+open*36)),Quaternion.Euler(-17,-13,-102+open*73),
                    HoldPose.Fruit,-.22f*open+.018f*breath);
            }
            else if(armed)
            {
                bool slim=variant==1,air=Style==2,lens=Style==3;
                var trigger=slim?V(.089f,-.259f,-.164f):V(.133f,-.279f,-.190f);
                float press=Smooth(.16f,.77f,shot);
                float inspect=Holding10;
                if(inspect>0)trigger+=V(-.007f,studyId>=85?.041f:.016f,studyId>=85?.014f:.006f)*inspect;
                rightHand.Set(gun,trigger,slim?1.982f:1.815f,
                    ArmSeat10(trigger,Quaternion.Euler(-20+5*focus,-22-4*focus,-79+3*kick)),
                    slim?Quaternion.Euler(-7.87f,-4.55f,-79.8f):Quaternion.Euler(-8.58f,-14.06f,-82.18f),
                    HoldPose.Trigger,press);
                if(inspect>0)rightHand.RestThumb10(gun,inspect);

                // Each support point is in receiver space. The fan's square
                // lower lip needs a deeper grip than the round pressure tank.
                var wrist=slim?V(-.205f,-.159f,.162f):V(-.232f,-.212f,.157f);
                wrist+=air?V(-.026f,-.029f,.036f):lens?V(.022f,.021f,.073f):V(-.026f,.003f,-.027f);
                if(propId[weapon]==82)wrist+=V(.008f,.05f,.034f);
                if(propId[weapon]==83)wrist+=V(0,.011f,0);
                if(propId[weapon]==21)wrist=V(-.424f,-.132f,.034f);
                var palm=slim?Quaternion.Euler(13.39f,40.75f,158.29f):Quaternion.Euler(-1.04f,46.42f,161.69f);
                float t=owner?.ReloadProgress??0;
                float grab=CellReach(t);
                float arc=4*grab*(1-grab);
                var battery=cartridge.localRotation;
                var hold=cartridge.localPosition+battery*V(-.10f,-.029f,-.149f);
                var clearance=t<.47f?V(-.092f,-.086f,.011f):V(-.063f,-.108f,.057f);
                wrist=Vector3.Lerp(wrist,hold,grab)+clearance*arc;
                var forearm=Quaternion.Slerp(Quaternion.Euler(-25+focus*6,61+6*focus,143-4*kick),
                    Quaternion.Euler(-26,30,118),grab);
                palm=Quaternion.Slerp(palm,battery*Quaternion.Euler(-9,5,92),grab);
                palm*=Quaternion.Euler(8*arc,-12*arc,5*arc);
                SlidePalm10(ref wrist,ref palm);
                leftHand.Set(gun,wrist,size*1.10f,forearm,palm,HoldPose.Cradle,kick,CellGrip(t));
            }
            if(armed&&Holding10>0) Perform11(default);
            if(cooling)
                leftHand.Set(drink,V(-.055f,.153f,-.045f),size*1.15f,Quaternion.Euler(-29,22,88),
                    Quaternion.Euler(-5,10,96),HoldPose.Glass,.036f*tip,0,Smooth(.005f,.63f,raise));
        }
    }
}
