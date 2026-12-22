using UnityEngine;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        StreetActing streetFace;
        VisorActing visorFace;
        MechActing mechFace;
        LimeActing limeFace;
        PortraitRig portrait;
        StudioRig studio;
        internal bool HasActing => studio!=null || portrait!=null || faceReady || streetFace!=null || visorFace!=null || mechFace!=null || limeFace!=null;
        void EquipRival()
        {
            if(rivals[identity].studio!=null){studio=new StudioRig(body,rivals[identity].studio);return;}
            if(identity==Roster.Ken||identity==Roster.Bran){portrait=new PortraitRig(root,bones,body,identity);return;}
            RivalBoots.Fit(root,bones,identity);
            RivalMechanics.Fit(root,bones,identity);
            RivalTailoring.Fit(root,bones,identity);
            switch(identity)
            {
                case 3: case 4:
                    RivalStreet.Fit(root,bones,identity);
                    streetFace=StreetActing.Create(root,bones,identity);break;
                case 6: case 8: case 14: case 16: case 17:
                    mechFace=MechActing.Create(root,bones,identity);break;
                case 11:
                    RivalLime.Fit(root,bones);
                    limeFace=new LimeActing(root,bones,body);break;
                default:
                    RivalVisor.Fit(root,bones,identity);
                    visorFace=VisorActing.Create(root,bones,identity);break;
            }
        }
        void Perform(in FaceBeat f)
        {
            studio?.Apply(f);
            portrait?.Apply(f);
            streetFace?.Apply(f);
            visorFace?.Apply(f);
            mechFace?.Apply(f);
            limeFace?.Apply(f);
        }
    }
}
