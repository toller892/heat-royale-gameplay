using UnityEngine;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // The inner end of the clavicle follows the chest animation but is
        // unaffected by the arm solve. No feedback loop through the hands.
        internal Vector3 RightPocket
        {
            get
            {
                bool slim=look==1;
                var collar=root.InverseTransformPoint(bones[49].position);
                // UBC jersey contact sampled at the right pectoral. Jackets
                // and the slimmer runner have different chest depths.
                return collar+new Vector3(slim?.098f:.116f,slim?-.068f:-.082f,slim?.081f:.043f);
            }
        }
        internal Vector3 WristAt(int side)=>bones[side>0?46:22].position;
    }

    public sealed partial class HeroModel
    {
        // A collapsible shoulder brace keeps the gauge, fan or sight open in
        // the middle. Geometry is shared by all runners using the same gun.
        readonly Transform[] braces=new Transform[4];
        const float PadEnd=.324f;
        static readonly Vector3 Shoe=new Vector3(.043f,-.046f,-.203f);
        static void StockMesh(HeroSculpt b,int kind)
        {
            int trim=kind==1?Chili:kind==2?Turbine:Sun;
            int line=kind==2?Glacier:Lemon;
            b.Box(Navy,V(0,-.043f,-.017f),V(.113f,.091f,.102f),.019f);
            b.Box(trim,V(0,-.039f,-.069f),V(.115f,.087f,.032f),.009f);
            for(int j=-1;j<=1;j+=2)
            {
                float x=.035f*j;
                b.Rod(Steel,V(x,-.04f,-.064f),V(x,.021f,-.266f),.018f,.018f,9);
                b.Rod(Ink,V(x,-.059f,-.075f),V(x,-.073f,-.262f),.015f,.015f,9);
                b.Rod(line,V(x,-.069f,-.212f),V(x,-.071f,-.238f),.016f,.016f,9);
            }
            b.Box(Ink,V(0,0,-.271f),V(.129f,.204f,.067f),.024f,default,2);
            b.Box(trim,V(0,0,-.29f),V(.135f,.20f,.024f),.009f);
            b.Box(Navy,V(0,0,-.31f),V(.122f,.189f,.028f),.012f);
            for(int i=-1;i<=1;i++)b.Box(Steel,V(0,i*.036f,-.321f),V(.089f,.009f,.008f),.003f);
        }

        float drawTime,ringDown;
        int lastCarry;
        Vector3 carryLag,carryRate;
        Vector3 stockSeat,triggerPoint,saddlePoint,carryHeel;
        internal float SupportError => Vector3.Distance(runner.WristAt(-1),gun.TransformPoint(saddlePoint));
        internal float TriggerError => Vector3.Distance(runner.WristAt(1),gun.TransformPoint(triggerPoint));
        internal float PadError => Vector3.Distance(Root.TransformPoint(stockSeat),
            gun.TransformPoint(carryHeel));
        internal Vector3 GunAxis=>gun.forward;

        Vector3 SetBrace(float extension)
        {
            Transform s=braces[weapon];
            // Use the imported stock if present, otherwise fit the original
            // extendable brace to that specific receiver.
            var form=forms[weapon];
            if(form.stock || form.mesh.bounds.min.z<-.36f || propId[weapon]==21)
            {
                if(s)Show(s,false);
                return V(0,-.043f,Mathf.Clamp(form.mesh.bounds.min.z,-.65f,-.31f));
            }
            if(!s)
            {
                int kind=Style;
                s=braces[weapon]=HeroSculpt.Part(items[weapon],"Telescoping pad "+kind,b=>StockMesh(b,kind));
                s.gameObject.layer=gun.gameObject.layer;
                s.localPosition=Shoe;
            }
            Show(s,true);
            s.localPosition=V(Shoe.x,Shoe.y,Mathf.Max(Shoe.z,form.mesh.bounds.min.z+.038f));
            s.localScale=V(1,1,extension);
            return s.localPosition-Vector3.forward*(PadEnd*extension);
        }

        void CarryDynamics(float dt,float shot,bool show,bool armed)
        {
            if(show||!armed||owner==null)
            {
                drawTime=ringDown=0;lastCarry=0;carryRate=carryLag=Vector3.zero;
                return;
            }
            if(lastCarry!=weapon){drawTime=0;lastCarry=weapon;}
            // A fresh shot can always interrupt a draw. Retain a raised
            // stance for the follow-up, even as the player keeps moving.
            drawTime=shot>0?1:Mathf.MoveTowards(drawTime,1,dt*(Style==2?4.4f:5.6f));
            ringDown=Mathf.Max(shot>0?1:0,ringDown-dt*3.25f);
            Vector3 a=Quaternion.Inverse(Root.rotation)*owner.acceleration;
            Vector3 sway=V(Mathf.Clamp(a.z*.055f,-2,2)+owner.impact*5.8f+owner.takeoff*2.2f,
                -Mathf.Clamp(owner.yawRate,-300,300)*.016f,
                Mathf.Clamp(a.x*.073f,-3.2f,3.2f)-Mathf.Clamp(owner.yawRate,-300,300)*.009f);
            carryLag=Vector3.SmoothDamp(carryLag,sway,ref carryRate,Style==2?.099f:.072f,135f,dt);
        }

        void ShoulderPose(Vector3 spine,float time,float pace,float dash,float pitch,float ads,float swap,
            float lift,float fold,float breath,float kick,bool show,float size,float scale)
        {
            bool wide=Style==2,lens=Style==3,suri=variant==1;
            float draw=1-Smooth(0,1,drawTime);
            float loose=(1-ads)*(1-ringDown)*(1-swap);
            float run=pace*loose;
            float boot=Mathf.Sqrt(Mathf.Max(0,dash))*loose;
            float step=runner.StridePhase*Tau;
            float shift=Mathf.Sin(step)*run;
            float bob=Mathf.Sin(step*2-.55f)*run;
            float dip=Mathf.Clamp01(draw+boot);
            float impulse=kick*(wide?1.18f:lens?.83f:1)*(1-.42f*ads);
            float aim=Mathf.Clamp(pitch,-52,56);
            float down=Mathf.Clamp01(-aim/48f),up=Mathf.Clamp01(aim/50f);
            float shorten=Mathf.Max(Mathf.Max(lift,swap),Mathf.Max(dip,fold));
            float extend=show?.42f:Mathf.Lerp(wide?.89f:lens?1.04f:.96f,.51f,shorten)-.14f*impulse;
            Vector3 heel=carryHeel=SetBrace(extend);
            Vector3 position;
            Quaternion rotation;
            if(show)
            {
                // A lower, more relaxed cross-body presentation. Keep the
                // receiver and the left knuckles clear of the jersey.
                rotation=Quaternion.Euler((variant==2?14:suri?8:10)+(wide?-5:lens?-1:0)+1.45f*breath,
                    (lens?-66:wide?-69:-61)+1.8f*Mathf.Sin(time*1.38f),7f+.87f*breath);
                position=spine+V(.024f+(wide?.012f:0),-.023f+(wide?-.009f:lens?.01f:0)+.008f*breath,
                    wide?.353f:.336f)*size;
                // Let the muzzle drop as the support hand comes free. The
                // trigger hand remains attached to the authored receiver.
                float easeOff=runner.LooseArm22;
                rotation=Quaternion.Euler(8f*easeOff,19f*easeOff,15f*easeOff)*rotation;
                position+=V(.060f,-.072f,.035f)*easeOff;
            }
            else
            {
                float ease=(1-.75f*ads)*(1-.85f*ringDown);
                float low=(wide?5.5f:lens?1:3)*loose;
                var angles=V(-aim-5.6f*impulse+low+13*lift+26*dip+5.6f*run+1.27f*bob,
                    -3.3f*(1-ads)+16*lift-19*dip-4*run+2.2f*shift,
                    (wide?-1:2)*(1-ads)+.85f*breath*ease-8*run+1.45f*shift-9*dip);
                rotation=Quaternion.Euler(angles+carryLag*ease);
                // Locate the back of the pad first. The weapon and both hands
                // revolve around it, including during kick and shoulder lift.
                stockSeat=runner.RightPocket+V(.012f+.111f*lift-.026f*ads+.008f*shift,
                    -.037f*(1-ads)-.022f*run-.054f*dip+.006f*breath*ease+.004f*bob-.046f*lift+.042f*down,
                    .031f*run+.078f*down+.063f*up+.084f*dip-.013f*impulse)*size;
                position=stockSeat-rotation*(heel*scale);
                // Retract across the torso before rotating the magazine well.
                rotation=Quaternion.Slerp(rotation,Quaternion.Euler(32,-74,10),fold);
                position=Vector3.Lerp(position,spine+V(.035f,-.058f,.264f)*size,fold);
                float tap=swap>0?CellImpulse(owner.ReloadProgress):0;
                rotation*=Quaternion.Euler(8*swap-1.9f*tap,-15*swap,-23*swap+2.3f*tap);
                position+=V(-.015f,.025f,.023f)*swap+V(.005f,.014f,0)*tap;
            }
            ApplyGun(position,rotation,scale);
        }
    }
}
