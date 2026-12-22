using UnityEngine;
namespace HeatRoyale
{
    // All channels belong to a particular performer. Look directions are signed
    // in head-local space, independent from the gameplay camera and weapon IK.
    internal struct FaceBeat
    {
        internal float age,blink,squint,bright,focus,warm,hurt,joy,sad,breath;
        internal float smile,open,lift,gazeX,gazeY,slant;
    }

    internal sealed partial class CastRig
    {
        // Temporal accent, glance and return, then a second, smaller phrase.
        // Times are authored relative to the start of each fighter's greeting.
        struct Greeting
        {
            public float x,y,tilt,nod,smile,slant,lift,eyes,lids,part;
        }
        static float Accent(float t,float start,float peak,float hold,float end)
            =>FaceEase(start,peak,t)*(1-FaceEase(hold,end,t));

        Greeting Signature(float t)
        {
            var g=new Greeting();
            float A(float a,float b,float c,float d)=>Accent(t,a,b,c,d);
            switch(identity)
            {
                case 0: // Rio waits for eye contact before the crooked smile.
                    g.x=-.71f*A(.1f,.19f,.56f,.72f);
                    g.slant=A(.44f,.88f,1.34f,2.18f);g.lids=.17f*g.slant;
                    g.smile=.38f*A(.66f,1.05f,1.51f,2.66f);
                    g.nod=-4*A(.51f,.94f,1.13f,1.75f); break;
                case 1: // Suri looks up, eyes brighten first, cheeks follow.
                    g.y=.52f*A(.08f,.23f,.51f,.74f);
                    g.lift=.75f*A(.09f,.33f,.52f,.94f);g.eyes=g.lift;
                    g.smile=.66f*A(.35f,.85f,1.4f,2.53f);
                    g.tilt=4*g.smile;g.nod=2.9f*A(.77f,1,1.1f,1.45f);
                    g.part=.24f*A(.45f,.68f,.8f,1.23f);break;
                case 2: // Kai marks two beats in the headphones and softens.
                    g.x=.76f*A(.07f,.22f,.85f,1.08f);
                    g.lids=.27f*A(.27f,.56f,.76f,1.07f);
                    g.nod=4.5f*A(.27f,.42f,.44f,.69f)+2.6f*A(.83f,1,1.06f,1.33f);
                    g.slant=-.86f*A(.87f,1.19f,1.5f,2.2f);g.smile=-.29f*g.slant;break;
                case 3: // Mango peeks over the rims; grin pulls to one side.
                    g.y=-.7f*A(.08f,.19f,.46f,.65f);g.slant=.91f*A(.46f,.77f,1.6f,2.1f);
                    g.nod=-6*A(.19f,.57f,.91f,1.6f);g.tilt=-3.5f*g.slant;
                    g.smile=.64f*A(.51f,.89f,1.45f,2.42f);g.part=.27f*g.smile;break;
                case 4: // Kaya reads to one side, then looks up through her glasses.
                    g.x=-.56f*A(.01f,.14f,.59f,.8f);g.y=-.67f*A(.01f,.16f,.53f,.67f);
                    g.nod=4*A(.12f,.43f,.57f,.97f);g.lift=.78f*A(.58f,.78f,1.16f,1.68f);
                    g.eyes=g.lift;g.tilt=4.6f*A(.76f,1.11f,1.4f,2.44f);
                    g.smile=.69f*A(.83f,1.27f,1.81f,2.72f);g.slant=-.32f*g.smile;break;
                case 5: // Pepper's optics snap to the start line.
                    g.x=.94f*A(.06f,.14f,.34f,.5f);g.lids=.41f*A(.15f,.35f,.56f,.78f);
                    g.eyes=A(.58f,.89f,1.12f,1.8f);g.nod=5*g.eyes;
                    g.slant=.86f*A(1.06f,1.21f,1.37f,1.78f);break;
                case 6: // Toast racks focus from near to far.
                    g.y=-.81f*A(0,.14f,.49f,.78f);g.eyes=A(.3f,.58f,1.02f,1.58f);
                    g.tilt=-7*g.eyes;g.lids=.46f*A(1.15f,1.36f,1.47f,1.8f);
                    g.nod=-3.4f*A(.71f,1.15f,1.56f,2.4f);break;
                case 7: // Basil watches from the shadow of the hood.
                    g.x=-.95f*A(.18f,.27f,1.02f,1.2f);g.y=.38f*A(.5f,.68f,.89f,1.14f);
                    g.slant=-.91f*A(.33f,.55f,1.15f,1.81f);
                    g.nod=4*A(.68f,1.24f,1.56f,2.29f);g.lids=.42f*g.nod*.25f;break;
                case 8: // Sago checks both gauges, then settles with a small bob.
                    g.x=.72f*A(.02f,.16f,.36f,.54f)-.63f*A(.4f,.58f,.85f,1.02f);
                    g.tilt=-5.8f*g.x;g.lift=.89f*A(.71f,1,1.34f,1.92f);g.eyes=g.lift;
                    g.nod=3.6f*A(1.05f,1.22f,1.26f,1.55f);break;
                case 9: // Lychee's butterfly mask lifts, then winks.
                    g.eyes=.91f*A(.07f,.32f,.76f,1.13f);g.slant=A(.52f,.68f,.82f,1.16f);
                    g.smile=.92f*A(.38f,.74f,1.44f,2.22f);g.tilt=5.6f*g.smile;
                    g.y=.74f*A(.85f,1.04f,1.37f,1.59f);break;
                case 10: // Mochi rocks back for a quiet, two-part chuckle.
                    g.smile=.89f*A(.23f,.62f,1.14f,2.13f);g.lids=.43f*g.smile;
                    g.part=.45f*A(.38f,.57f,.7f,1.17f);
                    g.nod=-5*g.smile+3*A(.64f,.81f,.84f,1)+2*A(1,1.14f,1.21f,1.48f);
                    g.slant=-.84f*g.smile;break;
                case 11: // Lime discovers something overhead and beams.
                    g.y=.85f*A(.06f,.18f,.78f,.98f);g.x=.7f*A(.21f,.33f,.63f,.83f);
                    g.eyes=A(.12f,.37f,.64f,1.05f);g.nod=-5*g.eyes;
                    g.tilt=-7*A(.24f,.59f,.84f,1.34f);g.lift=g.eyes;
                    g.smile=.87f*A(.78f,1.12f,1.65f,2.41f);g.part=.55f*A(.94f,1.19f,1.42f,1.87f);break;
                case 12: // Pandan lowers the guard in a measured salute.
                    g.lids=.46f*A(.14f,.47f,.85f,1.38f);g.y=-.86f*A(.06f,.29f,.66f,1);
                    g.nod=7*A(.2f,.67f,.76f,1.51f);g.lift=.73f*A(.87f,1.31f,1.47f,2.34f);break;
                case 13: // Wasabi sweeps the horizon and checks back.
                    g.x=.98f*A(.05f,.46f,.56f,.97f)-.84f*A(.59f,.92f,1.21f,1.55f);
                    g.lids=.5f*A(1.11f,1.44f,1.6f,2.27f);g.tilt=3*g.x;break;
                case 14: // Papaya locks the range finder on a high target.
                    g.y=.94f*A(.12f,.66f,.94f,1.1f)-.62f*A(.94f,1.1f,1.32f,1.61f);
                    g.eyes=.94f*A(.04f,.19f,.85f,1.21f);g.nod=-5.3f*g.y;
                    g.lids=.39f*A(1.33f,1.45f,1.68f,1.98f);break;
                case 15: // Coco peers through the monocle and tilts for a second look.
                    g.slant=-.95f*A(.09f,.37f,1.49f,2.23f);g.tilt=6.7f*g.slant;
                    g.x=-.78f*A(.09f,.28f,.64f,.8f);g.eyes=A(.68f,1.01f,1.53f,1.95f);
                    g.lift=.72f*g.eyes;g.nod=3.6f*A(.89f,1.25f,1.4f,2.35f);break;
                case 16: // Ginger makes a short challenge before raising the chin.
                    g.lids=.55f*A(.13f,.42f,.61f,1.06f);g.slant=.82f*A(.39f,.76f,1.04f,1.6f);
                    g.nod=4*A(.05f,.25f,.38f,.63f)-5*A(.48f,.97f,1.54f,2.43f);
                    g.eyes=.89f*A(.82f,1.13f,1.75f,2.47f);break;
                case Roster.Summer: // A quick look over her frames, then a soft tilt and a smile.
                    g.x=-.45f*A(.07f,.22f,.40f,.66f);
                    g.y=-.23f*A(.09f,.29f,.49f,.68f)+.37f*A(.58f,.83f,1.24f,1.94f);
                    g.lift=.44f*A(.51f,.82f,1.13f,1.83f);
                    g.tilt=4.6f*A(.43f,1.08f,1.42f,2.55f);
                    g.smile=.21f*A(.71f,1.19f,1.88f,3.16f);
                    g.nod=3.4f*A(.18f,.64f,1.11f,1.85f)-1.68f*A(1.31f,1.73f,1.99f,2.77f);
                    g.slant=-.25f*g.lift;break;
                case Roster.Bran: // A sidelong glance, raised brow, then a quick chin lift.
                    g.x=.61f*A(.04f,.18f,.48f,.72f);
                    g.y=-.19f*A(.11f,.24f,.38f,.65f)+.17f*A(.66f,.79f,1.15f,1.46f);
                    g.slant=.68f*A(.19f,.51f,.79f,1.51f);
                    g.lift=.27f*A(.33f,.61f,.98f,1.45f);
                    g.nod=-3.36f*A(.52f,.81f,.95f,1.39f)+1.36f*A(1.04f,1.36f,1.45f,1.91f);
                    g.tilt=2.34f*A(.49f,.86f,1.21f,2.01f);
                    g.smile=.213f*A(.41f,.94f,1.26f,2.38f);
                    g.eyes=.32f*A(.37f,.74f,1.14f,1.44f);break;
                case Roster.Ken: // Makes eye contact and gives a quiet nod.
                    g.x=-.49f*A(.18f,.31f,.47f,.63f);
                    g.lift=.29f*A(.34f,.61f,.78f,1.32f);
                    g.smile=.074f*A(.42f,.98f,1.49f,2.38f);
                    g.eyes=.59f*A(.21f,.54f,1.17f,1.87f);
                    g.nod=4.4f*A(.78f,1.13f,1.17f,1.57f)-1.43f*A(1.19f,1.57f,1.64f,2.1f);
                    g.slant=-.18f*g.lift;g.tilt=-1.4f*A(.33f,.94f,1.78f,2.68f);break;
                case 17: // Mint meets the player's glance and smiles in two crescents.
                    g.x=.67f*A(.08f,.2f,.51f,.75f);g.tilt=5*A(.25f,.57f,.82f,1.36f);
                    g.smile=A(.61f,.95f,1.49f,2.05f);
                    g.nod=3.3f*A(.82f,1.02f,1.08f,1.46f);g.eyes=.86f*A(1.51f,1.78f,1.95f,2.5f);break;
            }
            return g;
        }
    }
}
