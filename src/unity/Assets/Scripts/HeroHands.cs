using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // Use the exact same hand topology, UVs, weights and animation retarget
        // as the runner. The camera only needs one forearm, wrist and 5 digits.
        internal sealed partial class ViewHand
        {
            readonly Skin skin;
            readonly int offset;
            readonly Transform[] bone=new Transform[22];
            readonly Quaternion neutral;
            readonly Transform root;
            readonly Transform chronograph;
            readonly Quaternion[] contact=new Quaternion[20];
            readonly Quaternion[] hilt19=new Quaternion[20];
            internal Vector3 Joint(int j)=>bone[j].position;
            internal Vector3 Wrist=>root.position;
            internal enum Grip { Loose, Trigger, Cradle, Fruit, Glass, Hilt }

            // Each palette is shared by both hands and cuffs. The renderer's
            // property block is reserved for HeroModel's transient heat tint.
            static readonly Mesh[,] gloveMeshes=new Mesh[Roster.Count,2];
            static Material[] glovePaint;

            [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
            static void ReleaseGloves()
            {
                foreach(var mesh in gloveMeshes)if(mesh)Object.Destroy(mesh);
                System.Array.Clear(gloveMeshes,0,gloveMeshes.Length);
                if(glovePaint==null)return;
                foreach(var paint in glovePaint)if(paint)Object.Destroy(paint);
                glovePaint=null;
            }

            // Seven stitched rows per patch in roster order. Store the small
            // silhouettes directly on the material, without a texture atlas.
            static readonly byte[,] marks={
                { 12, 10, 28, 62,126,124, 56}, // Mango
                {  8, 42,107, 62, 28,  8,  8}, // Kaya
                {  6,  2, 14, 30, 28, 56, 96}, // Pepper
                { 62, 65, 73, 42, 34, 34, 62}, // Toast
                {  3, 15, 29, 59, 54, 28, 32}, // Basil
                {  8, 28,  8, 34,119, 34,  0}, // Sago
                { 36, 24, 60, 90,126,126, 60}, // Lychee
                {  0, 28, 62,127, 85, 62,  0}, // Mochi
                { 28, 42, 73,127, 73, 42, 28}, // Lime
                {  8, 20, 42, 42, 42, 28,  8}, // Pandan
                {  8, 28, 56, 30, 60, 65,127}, // Wasabi
                {  8, 28, 54, 99,107, 99, 62}, // Papaya
                { 28, 54,107,119,127, 62, 28}, // Coco
                {  4, 54, 30, 12, 62, 88, 16}, // Ginger
                { 65, 99,119, 54, 28,  8,  8}, // Mint
                { 98,100,104,112,104,100, 98}, // Ken • embroidered K
                {  8, 12, 44, 46, 62,127, 54}, // Bran • sailboat
                {  8, 34, 28, 93, 28, 34,  8}  // Summer • sun pin
            };

            static Material GlovePaint(int slot)
            {
                glovePaint??=new Material[Roster.Tones.Length];
                if(glovePaint[slot])return glovePaint[slot];
                var paint=new Material(Resources.Load<Shader>("Glove")) {name="Field glove "+slot};
                paint.SetColor("_Tone",slot==Roster.Summer ? Art.Tint("169575"):Roster.Tones[slot]);
                paint.SetColor("_Accent",slot==Roster.Summer ? Art.Tint("FFBD41"):Roster.Details[slot]);
                int row=slot-3;
                paint.SetVector("_RowsA",new Vector4(marks[row,0],marks[row,1],marks[row,2],marks[row,3]));
                paint.SetVector("_RowsB",new Vector4(marks[row,4],marks[row,5],marks[row,6],0));
                return glovePaint[slot]=paint;
            }

            public ViewHand(Transform parent,int look,int side,int slot=0)
            {
                skin=cache[look]??(cache[look]=new Skin(look));
                offset=side>0?24:0;
                root=Art.Group(parent,side>0?"Right forearm":"Left forearm");
                bone[21]=root;
                int hand=22+offset;
                var bind=Matrix4x4.identity;
                for(int j=hand;j>=0;j=skin.parent[j])
                    bind=Matrix4x4.TRS(skin.bindPos[j],skin.bindRot[j],Vector3.one)*bind;
                var canonical=Quaternion.AngleAxis(-90f*side,Vector3.up);
                neutral=canonical*bind.rotation;
                bone[20]=Art.Group(root,skin.name[hand]);
                bone[20].localRotation=neutral;
                for(int i=19;i>=0;i--)
                {
                    int j=i+offset+2;
                    bone[i]=Art.Group(bone[Local(skin.parent[j])],skin.name[j],skin.bindPos[j]);
                    bone[i].localRotation=skin.bindRot[j];
                }
                bool gloved=slot>=3;
                int index=side>0?1:0;
                // The portrait fighters have their own rigged hands and share only the animation.
                bool ownHands=slot==Roster.Ken || slot==Roster.Bran || slot==Roster.Summer;
                int geometry=ownHands?slot:look;
                var m=gloved?gloveMeshes[geometry,index]:null;
                if(!m)
                {
                    var source=ownHands?(rivals[slot]??=new RivalSkin(slot)).mesh:skin.mesh;
                    m=Extract(source,ownHands?slot:-1,bind.GetColumn(3),canonical,side);
                    var poses=new Matrix4x4[bone.Length];
                    for(int i=0;i<bone.Length;i++)poses[i]=bone[i].worldToLocalMatrix*root.localToWorldMatrix;
                    m.bindposes=poses;
                    if(gloved)
                    {
                        Tailor(m,side,look==1);
                        gloveMeshes[geometry,index]=m;
                    }
                }
                var renderer=Art.Group(root,"UBC hand").gameObject.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh=m;
                if(gloved)renderer.sharedMaterial=GlovePaint(slot);
                else
                {
                    if(!skin.handMaterial)
                    {
                        skin.handMaterial=new Material(Resources.Load<Shader>("Palm")) {mainTexture=skin.mat.mainTexture};
                        skin.handMaterial.SetFloat("_Look",look);
                        skin.handMaterial.SetTexture("_SkinNormal",skin.mat.GetTexture("_SkinNormal"));
                        skin.handMaterial.SetTexture("_RoughMap",skin.mat.GetTexture("_RoughMap"));
                    }
                    renderer.sharedMaterial=skin.handMaterial;
                }
                renderer.bones=bone;
                renderer.rootBone=root;
                renderer.quality=SkinQuality.Bone4;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;
                renderer.updateWhenOffscreen=true;
                renderer.skinnedMotionVectors=false;
                renderer.localBounds=new Bounds(Vector3.zero,Vector3.one*3.2f);
                if(slot==Roster.Summer)SummerWrist(root,side);
                else if(slot==Roster.Ken)chronograph=KenWrist(root,side);
                else
                {
                    int bandIndex=root.childCount;
                    Wristwear.Fit(root,look,side);
                    if(gloved)root.GetChild(bandIndex).GetComponent<MeshRenderer>().sharedMaterial=renderer.sharedMaterial;
                }
                FitFingers(look==1,side>0);
            }

            // In the first-person wrist frame the hoodie ends 73 mm behind
            // the palm. Recreate the ribbed hem and her left jade bangle there.
            static void SummerWrist(Transform arm,int side)
            {
                HeroSculpt.Part(arm,side<0?"Woven band SUMMER jade":"Woven band SUMMER cuff",b=>{
                    HeroSculpt.Ring Edge(float z,float lift)=>new HeroSculpt.Ring(
                        new Vector3(-side*z*.022f,0,z),.032f-.064f*z+lift,.026f-.080f*z+lift);
                    b.Loft(side<0?0xF4EDDD:0x12745E,Vector3.right,36,
                        Edge(-.139f,-.01f),Edge(-.137f,.004f),Edge(-.11f,.003f),
                        Edge(-.077f,.003f),Edge(-.074f,.001f),Edge(-.073f,-.008f));
                    void Stripe(float center,int color)=>b.Loft(color,Vector3.right,36,
                        Edge(center-.002f,.0028f),Edge(center-.0016f,.0036f),
                        Edge(center+.0016f,.0036f),Edge(center+.002f,.0028f));
                    Stripe(-.099f,0xFFBD41);
                    Stripe(-.095f,0x142332);
                    Stripe(-.091f,0xE63143);
                    if(side>0)return;
                    b.Loft(0xB5E1BC,Vector3.right,48,Edge(-.057f,-.005f),
                        Edge(-.0568f,.001f),Edge(-.055f,.004f),Edge(-.052f,.0056f),
                        Edge(-.048f,.006f),Edge(-.044f,.0056f),Edge(-.041f,.004f),
                        Edge(-.0392f,.001f),Edge(-.039f,-.005f));
                    b.Loft(0xE6F5CE,Vector3.right,48,Edge(-.046f,.0057f),
                        Edge(-.045f,.0062f),Edge(-.044f,.0055f));
                },true);
            }

            // KEN's forearm has a level elliptical section. Fit the strap to
            // that section, with its dial fixed to the arm during wrist turns.
            static Transform KenWrist(Transform arm,int side)
            {
                const int ink=0x25273C,brass=0xF5B447,pearl=0xE0D7F7;
                var dial=new Vector3(.0004f,.048f,-.053f);
                var strap=HeroSculpt.Part(arm,side<0?"Woven band KEN watch":"Woven band KEN cuff",b=>{
                    HeroSculpt.Ring Edge(float d,float lift)=>new HeroSculpt.Ring(
                        new Vector3(-.0004f*side,-.001f,d-.053f),
                        .044f-.11f*d+lift,.035f-.18f*d+lift);
                    float h=side<0?.017f:.012f;
                    b.Loft(ink,Vector3.right,40,Edge(-h,-.012f),Edge(-h,-.002f),
                        Edge(-h+.002f,0),Edge(h-.002f,0),Edge(h,-.002f),Edge(h,-.012f));
                    for(int edge=-1;edge<=1;edge+=2)
                    {
                        float d=(h-.003f)*edge;
                        b.Loft(brass,Vector3.right,40,Edge(d-.0013f,-.0004f),
                            Edge(d-.0009f,.0005f),Edge(d+.0009f,.0005f),Edge(d+.0013f,-.0004f));
                    }
                    if(side>0)return;
                    Vector3 Axis(float y)=>dial+Vector3.up*y;
                    b.Rod(0x545365,Axis(-.017f),Axis(-.007f),.026f,.028f,40);
                    b.Rod(brass,Axis(-.007f),Axis(-.003f),.028f,.026f,40);
                    b.Rod(0x202034,Axis(-.003f),Axis(-.001f),.023f,.023f,40);
                    b.Rod(brass,Axis(-.01f)+Vector3.right*.026f,Axis(-.01f)+Vector3.right*.030f,.003f);
                    for(int i=0;i<12;i++)
                    {
                        var direction=Quaternion.Euler(0,30*i,0)*Vector3.forward;
                        bool quarter=i%3==0;
                        b.Rod(quarter?brass:pearl,dial+direction*(quarter?.015f:.0175f),
                            dial+direction*.0206f,quarter?.0011f:.0007f,-1,8);
                    }
                    b.Rod(brass,Axis(.0004f),Axis(.0004f)+new Vector3(-.009f,0,.006f),.0016f,.0009f);
                    b.Rod(pearl,Axis(.0016f),Axis(.0016f)+new Vector3(.013f,0,.008f),.0012f,.0007f);
                    b.Rod(brass,Axis(0),Axis(.004f),.0023f);
                },true);
                if(side>0)return null;
                var sweep=HeroSculpt.Part(strap,"Woven band KEN seconds",b=>
                    b.Rod(0xFF6535,Vector3.back*.004f,Vector3.forward*.0195f,.00073f,.0005f,8),true);
                sweep.localPosition=dial+Vector3.up*.0029f;
                return sweep;
            }

            // Store rest-space millimetres, the panel height and progression
            // along each digit. The UVs flex with the original skin weights.
            void Tailor(Mesh mesh,int side,bool slim)
            {
                var knuckles=new Vector3[5];
                var fingers=new Vector3[5];
                for(int j=0;j<5;j++)
                {
                    knuckles[j]=root.InverseTransformPoint(bone[4*j+3].position);
                    fingers[j]=root.InverseTransformPoint(bone[4*j].position)-knuckles[j];
                }
                var points=mesh.vertices;
                var normals=mesh.normals;
                var pattern=new List<Vector4>(points.Length);
                var surface=new List<Vector3>(points.Length);
                for(int i=0;i<points.Length;i++)
                {
                    var p=points[i];
                    float nearest=float.MaxValue,along=-1;
                    for(int j=0;j<5;j++)
                    {
                        var delta=p-knuckles[j];
                        float t=Vector3.Dot(delta,fingers[j])/Mathf.Max(.00001f,fingers[j].sqrMagnitude);
                        float distance=(delta-fingers[j]*Mathf.Clamp01(t)).sqrMagnitude;
                        if(distance<nearest){nearest=distance;along=t;}
                    }
                    // Negative w identifies the glove. The existing woven cuff
                    // uses its own non-negative finish code in this channel.
                    pattern.Add(new Vector4(p.x*side*1000f,p.y*1000f,p.z*1000f,-1));
                    surface.Add(new Vector3(along,normals[i].y,p.z*(slim?1280f:1000f)));
                }
                mesh.SetUVs(0,pattern);
                mesh.SetUVs(1,surface);
                mesh.name="Field glove "+mesh.name;
            }

            // Fit UBC bind, closed and pistol poses to the actual grips. The
            // profiles are in source digit order (index, middle, little, ring,
            // thumb). For a wide cradle, the thumb abducts beyond the rest pose.
            static Vector3 AxisVector(Quaternion delta)
            {
                delta.ToAngleAxis(out float degrees,out var axis);
                return axis*(degrees>180?degrees-360:degrees);
            }
            void FitFingers(bool slim,bool trigger)
            {
                // The hilt is round. Wrap the index and oppose the thumb
                // instead of leaving a gap for the trigger guard.
                float[] wrap=slim?new[]{.36f,.712f,.28f,.446f,.375f}:new[]{.195f,.715f,.236f,.466f,.511f};
                float[] oppose=slim?new[]{.464f,-.152f,.232f,.138f,-.3f}:new[]{.55f,-.30f,.177f,0,-.3f};
                float[] curl=trigger?
                    (slim?new[]{-.053f,.562f,.247f,.499f,.322f}:new[]{-.07f,.477f,.177f,.458f,.415f}):
                    (slim?new[]{-.141f,-.054f,-.057f,-.031f,-.32f}:new[]{-.32f,-.268f,-.32f,-.32f,-.32f});
                float[] reach=trigger?
                    (slim?new[]{1.05f,-.07f,.218f,.003f,-.07f}:new[]{.887f,-.07f,.226f,-.034f,-.07f}):
                    (slim?new[]{.596f,.387f,.249f,.234f,.01f}:new[]{.862f,.704f,.50f,.579f,.01f});
                for(int i=0;i<20;i++)
                {
                    if(i%4==0)continue;
                    int boneId=i+offset+2,digit=i/4;
                    var rest=skin.bindRot[boneId];
                    var inverse=Quaternion.Inverse(rest);
                    var fistAxis=AxisVector(inverse*skin.clips[0].rotations[0][boneId]);
                    var triggerAxis=AxisVector(inverse*skin.clips[3].rotations[0][boneId]);
                    Quaternion Fit(Vector3 arc)=>rest*(arc.sqrMagnitude>.00001f?Quaternion.AngleAxis(arc.magnitude,arc.normalized):Quaternion.identity);
                    contact[i]=Fit(fistAxis*curl[digit]+triggerAxis*reach[digit]);
                    if(trigger)hilt19[i]=Fit(fistAxis*wrap[digit]+triggerAxis*oppose[digit]);
                }
            }

            // Bone order follows the two UBC source rigs in Tools/bake.py.
            int Local(int global)
            {
                int j=global-offset-2;
                return j<0||j>20 ? 21 : j;
            }

            Mesh Extract(Mesh mesh,int owner,Vector3 wrist,Quaternion canonical,int side)
            {
                var points=mesh.vertices;var normals=mesh.normals;var uv=mesh.uv;
                bool authored=owner>=0;
                var surfaces=authored?null:mesh.uv2;
                var finish=authored?mesh.colors32:null;
                var weights=mesh.boneWeights;var indices=mesh.triangles;
                if(owner==Roster.Summer)rivals[owner].studio.RestHands(points,normals,weights,finish);
                var map=new int[points.Length];
                var p=new List<Vector3>();var n=new List<Vector3>();var t=new List<Vector2>();
                var w=new List<BoneWeight>();var triangles=new List<int>();
                int Add(int a)
                {
                    if(map[a]!=0)return map[a]-1;
                    var b=weights[a];
                    b.boneIndex0=Local(b.boneIndex0);b.boneIndex1=Local(b.boneIndex1);
                    b.boneIndex2=Local(b.boneIndex2);b.boneIndex3=Local(b.boneIndex3);
                    // Keep the cropped elbow behind the lower edge of the
                    // camera, even at the farthest point of a throw.
                    var local=canonical*(points[a]-wrist);
                    local.z+=Mathf.Min(0,local.z+.12f)*10f;
                    p.Add(local);
                    n.Add(canonical*normals[a]);t.Add(uv[a]);w.Add(b);
                    map[a]=p.Count;return p.Count-1;
                }
                for(int k=0;k<indices.Length;k+=3)
                {
                    int a=indices[k],b=indices[k+1],c=indices[k+2];
                    // Authored bodies mark forearm and finger surfaces with
                    // alpha 68. Exclude jewellery, cuffs and clothing here.
                    if(authored?finish[a].a!=68:surfaces[a].x>.1f)continue;
                    Vector3 center=(points[a]+points[b]+points[c])/3f;
                    if(center.y<1.19f||side*(center.x-wrist.x)<-.235f)continue;
                    triangles.Add(Add(a));triangles.Add(Add(b));triangles.Add(Add(c));
                }
                var result=new Mesh{name=(authored?Roster.Names[owner]+" • ":"View • ")+skin.name[22+offset]};
                result.SetVertices(p);result.SetNormals(n);result.SetUVs(0,t);result.SetUVs(2,p);
                result.boneWeights=w.ToArray();result.SetTriangles(triangles,0);
                if(!authored)result.RecalculateTangents();
                return result;
            }

            // Pos and rotations are in the carrying object's frame. A separate
            // wrist pivot lets the digits follow the grip independently of elbow.
            public void Set(Transform frame,Vector3 pos,float size,Quaternion arm,
                            Quaternion hand,Grip grip,float tension,float grab=0,float mix=1)
            {
                var p=frame.localPosition+frame.localRotation*(pos*frame.localScale.x);
                if(offset==0)
                {
                    // The palm is locked to the magazine, but pronation at
                    // the elbow must not follow the magazine's entire roll.
                    // Guide the forearm toward a low elbow outside the frame.
                    var elbow=new Vector3(-.54f,-.98f,.075f);
                    var direction=Quaternion.Inverse(frame.localRotation)*(p-elbow);
                    arm=Quaternion.FromToRotation(arm*Vector3.forward,direction)*arm;
                }
                if(mix<1)
                {
                    root.SetLocalPositionAndRotation(Vector3.Lerp(root.localPosition,p,mix)
                        +Vector3.down*(.32f*mix*(1-mix)),Quaternion.Slerp(root.localRotation,frame.localRotation*arm,mix));
                    root.localScale=Vector3.Lerp(root.localScale,Vector3.one*(size*frame.localScale.x),mix);
                    Bend(arm,hand,grip,tension,grab,mix);
                    return;
                }
                root.SetLocalPositionAndRotation(p,frame.localRotation*arm);
                root.localScale=Vector3.one*(size*frame.localScale.x);
                Bend(arm,hand,grip,tension,grab);
            }
            // Bend() writes a fresh grasp each frame. Oppose the thumb around
            // the stock in receiver space, instead of rotating the trigger finger.
            internal void RestThumb10(Transform receiver,float amount)
            {
                var thumb=bone[19];
                thumb.rotation=Quaternion.AngleAxis(-24*amount,receiver.up)*thumb.rotation;
            }
            public void Ready(Vector3 pos,float size,Quaternion arm,Quaternion hand,float tension)
            {
                root.SetLocalPositionAndRotation(pos,arm);
                root.localScale=Vector3.one*size;
                Bend(arm,hand,Grip.Loose,tension);
            }
            void Bend(Quaternion arm,Quaternion hand,Grip grip,float tension,float grab=0,float mix=1)
            {
                if(chronograph)chronograph.localRotation=Quaternion.AngleAxis(6f*Mathf.Repeat(Time.time,60),Vector3.up);
                var wrist=Quaternion.Inverse(arm)*hand*neutral;
                bone[20].localRotation=mix>=1?wrist:Quaternion.Slerp(bone[20].localRotation,wrist,mix);
                var fist=skin.clips[0].rotations[0];
                var pistol=skin.clips[3].rotations[0];
                var relaxed=skin.clips[5].rotations[0];
                for(int i=0;i<20;i++)
                {
                    if(i%4==0)continue; // end markers carry no digit rotation
                    int j=i+offset+2;
                    int digit=i/4; // index, middle, little, ring, thumb
                    bool thumb=digit==4;
                    var rest=skin.bindRot[j];
                    var target=relaxed[j];
                    float close=0;
                    switch(grip)
                    {
                        case Grip.Loose:
                            target=Quaternion.Slerp(rest,target,thumb?.76f:.12f);
                            // The little finger is shorter and naturally falls away
                            // sooner. Ease that last joint to preserve its silhouette.
                            float restCurl=digit==0?.129f:digit==1?.141f:digit==2?.121f:.154f;
                            close=thumb?.19f+.34f*tension:restCurl+tension;
                            if(digit==2)close+=.082f*Mathf.SmoothStep(0,1,tension*2f);
                            break;
                        case Grip.Hilt:
                            target=hilt19[i];
                            break;
                        case Grip.Trigger:
                            target=contact[i];
                            close=digit==0?.14f*tension:0;
                            break;
                        case Grip.Cradle:
                            // Keep a broad, open palm under the barrel. Curl
                            // around a box only after contact with the magazine.
                            var cell=Quaternion.Slerp(rest,pistol[j],thumb?.48f:.27f);
                            cell=Quaternion.Slerp(cell,fist[j],thumb?.24f:.4f);
                            target=Quaternion.Slerp(contact[i],cell,grab);
                            close=thumb?0:.016f*tension*(1-grab);
                            break;
                        case Grip.Fruit:
                            target=Quaternion.Slerp(rest,target,.47f);
                            close=thumb?.02f:.18f+tension;
                            break;
                        case Grip.Glass:
                            target=rest;
                            close=thumb?.12f:.31f+tension;
                            break;
                    }
                    var q=Quaternion.Slerp(target,fist[j],close);
                    bone[i].localRotation=mix>=1?q:Quaternion.Slerp(bone[i].localRotation,q,mix);
                }
            }
        }
    }
}
