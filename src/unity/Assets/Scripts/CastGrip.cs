using UnityEngine;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // Close the two open hems on each of the six-ring bands from bake.py.
        // Keep the original indices and weights for the shared skinned mesh.
        static void FitWristbands(int look,Vector3[] vertices,Vector3[] normals,Vector2[] codes)
        {
            bool slim=look==1;
            float wrist=slim?.641f:.706f;
            float height=slim?1.418f:1.455f;
            float depth=slim?-.052f:-.061f;
            for(int i=0;i<vertices.Length;i++)
            {
                var p=vertices[i];
                float x=Mathf.Abs(p.x);
                if(codes[i].x!=4||x<wrist-.072f||x>wrist||Mathf.Abs(p.y-height)>.069f)continue;
                float side=Mathf.Sign(p.x), inset=wrist-x;
                bool inside=inset>.065f, outside=inset<.01f;
                bool rim=inside||outside;
                float radius=rim?.014f:(slim?.715f:.854f);
                float width=rim?radius/.054f:radius;
                if(rim)
                {
                    p.x=side*(wrist-(inside?.064f:.011f));
                    normals[i]=Vector3.right*(inside?-side:side);
                }
                p.y=height+(p.y-height)*width-(slim?0:.006f);
                p.z=depth+(p.z-depth)*width-(slim?.002f:.009f);
                vertices[i]=p;
            }
        }

        // Grip rotations use the same axes as ViewHand. In neutral pose
        // fingers point along +Z, palm down and the thumb faces inwards.
        internal enum Hold { Trigger, Support, Fruit, Drink, Hilt }

        internal void Reach(int side, Transform item, Vector3 mount, Quaternion palm,
            Hold hold, float action=0, float swap=0, float brace=0)
        {
            int id=side>0?46:22;
            Transform wrist=bones[id], lower=bones[id+1], upper=bones[id+2], clav=bones[id+3];
            // Kai has a taller, narrower scale on the common parent of the
            // weapon and rig. Solve distances before that scale is applied,
            // retaining world orientation so the rotations stay consistent.
            var undoScale=root.rotation;
            Vector3 SolvePoint(Vector3 p)=>undoScale*root.InverseTransformPoint(p);
            Vector3 target=SolvePoint(item.TransformPoint(mount));
            Quaternion hand=item.rotation*palm;
            float a=lower.localPosition.magnitude,b=wrist.localPosition.magnitude;

            // Start at a relaxed shoulder with some of the original clip's
            // movement. Let the clavicle lead the reach before full extension.
            var shoulder=root.rotation*new Vector3(side,-.14f+.06f*brace,side<0?.21f+.11f*brace:-.17f-.08f*brace);
            var anchor=SolvePoint(clav.position);
            var line=SolvePoint(upper.position)-anchor;
            var settle=Quaternion.FromToRotation(line,shoulder);
            clav.rotation=Quaternion.Slerp(Quaternion.identity,settle,.72f)*clav.rotation;
            float stretch=(target-SolvePoint(upper.position)).magnitude-(a+b-.062f);
            if(stretch>0)
            {
                var arc=Quaternion.FromToRotation(SolvePoint(upper.position)-anchor,target-anchor);
                clav.rotation=Quaternion.RotateTowards(Quaternion.identity,arc,
                    Mathf.Min(53,stretch*(look==1?482:353)))*clav.rotation;
            }

            Vector3 origin=SolvePoint(upper.position),vec=target-origin,axis=vec.normalized;
            float distance=Mathf.Clamp(vec.magnitude,.065f,a+b-.0035f);
            float along=(distance*distance+a*a-b*b)/(2*distance);
            // Keep clear of the ribcage while letting the wrist's direction
            // pull the elbow to the outside of a cross-body carry.
            float flare=side>0?.29f*brace:-.23f*brace-.24f*swap;
            Vector3 outboard=root.rotation*new Vector3(side*(1.12f+flare),-1.49f,-.29f);
            Vector3 pole=Vector3.ProjectOnPlane(outboard-hand*Vector3.forward*(.64f+.58f*swap),axis);
            if(pole.sqrMagnitude<.0001f)pole=Vector3.ProjectOnPlane(root.right*side,axis);
            pole.Normalize();
            Vector3 bend=Vector3.Cross(axis,pole)*side;
            Vector3 humerus=axis*along+pole*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
            Vector3 forearm=axis*distance-humerus;

            // Align the elbow hinge, not just the bone tips. The forearm
            // takes part of the palm roll so the wrist seam never folds over.
            Quaternion Align(int joint,Vector3 direction,Vector3 up)
            {
                var neutral=Quaternion.LookRotation(rest[joint]*skin.bindPos[joint-1],Vector3.up);
                return Quaternion.LookRotation(direction,up)*Quaternion.Inverse(neutral)*rest[joint];
            }
            upper.rotation=Align(id+2,humerus,bend);
            var natural=Align(id+1,forearm,bend);
            var palmAxis=Quaternion.FromToRotation(hand*Vector3.forward,forearm)*(hand*Vector3.up);
            lower.rotation=Quaternion.Slerp(natural,Align(id+1,forearm,palmAxis),.64f);
            wrist.rotation=hand*Quaternion.AngleAxis(-90*side,Vector3.up)*rest[id];

            // Blend finger joints independently; the trigger should flex
            // without closing the rest of the hand any tighter.
            var fist=skin.clips[0].rotations[0];
            var source=skin.clips[hold==Hold.Fruit?5:3].rotations[0];
            for(int i=0;i<20;i++)
            {
                if(i%4==0)continue;
                int j=id-20+i;
                bool thumb=i>=16;
                float curl,close;
                switch(hold)
                {
                    case Hold.Hilt:
                        curl=thumb?.78f:.81f;
                        close=thumb?.15f:i<4?.53f:.225f;
                        break;
                    case Hold.Trigger:
                        curl=thumb?.74f:i<4?.63f+.15f*brace:.78f;
                        close=thumb?.06f:i<4?.08f+.057f*brace+.23f*action:.055f;
                        break;
                    case Hold.Support:
                        curl=thumb?.49f:.49f+.13f*swap+.032f*brace;
                        close=thumb?.06f+.34f*swap:.155f+.013f*(i/4)+.03f*action+.303f*swap;
                        break;
                    case Hold.Fruit:
                        curl=.415f*(1-action);
                        close=(thumb?.064f:.161f)*(1-action);
                        break;
                    default:
                        curl=.17f;close=thumb?.18f:.24f;
                        break;
                }
                var rotation=Quaternion.Slerp(skin.bindRot[j],source[j],curl);
                bones[j].localRotation=Quaternion.Slerp(rotation,fist[j],close);
            }
            // Oppose the support thumb to the fingers over the near rail.
            if(hold==Hold.Support)
            {
                var thumb=bones[id-1];
                thumb.rotation=Quaternion.AngleAxis(55f*(1-swap),item.forward)*thumb.rotation;
            }
        }
    }
}
