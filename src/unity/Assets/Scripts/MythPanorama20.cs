using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // This is a transient first-person and third-person view layer.
        // It never changes the battle camera, field of view or exposure.
        Material panorama20;
        int panoramaWeapon20;
        float panoramaAt20;
        static readonly int panoramaData20=Shader.PropertyToID("_Panorama");
        static readonly int panoramaSun20=Shader.PropertyToID("_SunView");

        void BeginPanorama20(int id)
        {
            panoramaWeapon20=id;
            panoramaAt20=clock;
        }
        void ClearPanorama20(){panoramaWeapon20=0;}
        void DisposePanorama20()
        {
            if(panorama20)Destroy(panorama20);
        }
        void DrawPanorama20()
        {
            int id=panoramaWeapon20;
            bool casting=id>=85&&id<=91&&clock-panoramaAt20<2.6f;
            bool burning=starAge20>=0&&starAge20<10&&!LocalSunShield23&&!Climate.Inside(hero.Pos)&&!casting;
            if(burning)id=92;
            if(id<85||id>92||Event.current.type!=EventType.Repaint)return;
            float t=burning?starAge20:clock-panoramaAt20;
            float duration=id switch {85=>1.1f,86=>1.9f,87=>1.33f,88=>1.55f,89=>2.45f,90=>1.17f,92=>10,_=>2.6f};
            if(t<0||t>=duration){ClearPanorama20();return;}
            if(!panorama20)
            {
                var shader=Resources.Load<Shader>("MythPanorama20");
                if(!shader||!shader.isSupported){ClearPanorama20();return;}
                panorama20=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
            }
            float aspect=W/H;
            panorama20.SetVector(panoramaData20,new Vector4(id,t,duration,aspect));
            if(id==91)
            {
                Vector3 at=world.WorldToViewportPoint(world.transform.position+sunDir20*100f);
                // Align the first corona with the spell's sky position. The sun
                // remains world anchored even when the player turns away.
                float radius=.139f/Mathf.Tan(.5f*world.fieldOfView*Mathf.Deg2Rad);
                float visible=at.z>.1f&&!Climate.Inside(hero.Pos)?1:0;
                panorama20.SetVector(panoramaSun20,new Vector4(visible>0?(at.x-.5f)*aspect:0,
                    visible>0?at.y-.5f:0,radius,visible));
            }
            // Graphics.DrawTexture uses actual pixels. Restore the virtual HUD
            // transform before drawing the crosshair and the inventory.
            var m=GUI.matrix;
            GUI.matrix=Matrix4x4.identity;
            Graphics.DrawTexture(new Rect(0,0,Screen.width,Screen.height),
                Texture2D.whiteTexture,panorama20);
            GUI.matrix=m;
        }
    }
}
