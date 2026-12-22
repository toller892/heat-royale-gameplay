using System.Collections;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator FaceReel()
        {
            if(Screen.width!=1280||Screen.height!=800)Screen.SetResolution(1280,800,false);
            yield return new WaitForSecondsRealtime(.33f);
            const int rate=30,perCast=225;
            string dest=Path.Combine(folder,"FaceReel");
            Directory.CreateDirectory(dest);
            int number=0,oldRate=Time.captureFramerate;
            var end=new WaitForEndOfFrame();
            try
            {
                Time.captureFramerate=rate;
                Title();previewGun=0;inspect=1;
                foreach(int actor in new[]{1,2,0}) // Suri, Kai, Rio
                {
                    mood=0;
                    ChooseCast(actor);
                    for(int f=0;f<perCast;f++)
                    {
                        // Leave a beat after the flinch, and let the smile settle back to idle.
                        mood=f<32?0:f<72?1:f<118?2:f<151?3:f<193?4:0;
                        MenuPose(Frame);MenuPose(Frame);
                        yield return end;
                        var tex=ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(Path.Combine(dest,(number++).ToString("D4")+".jpg"),tex.EncodeToJPG(96));
                        Destroy(tex);
                    }
                    Expect(hero.model.Look==actor&&inspect==1&&phase==Phase.Title,"face close-up "+actor);
                }
                Expect(Screen.width==1280&&Screen.height==800,"1280x800 face recording");
                Debug.Log("KOPI FACES "+number+" "+dest);
            }
            finally {Time.captureFramerate=oldRate;}
            Application.Quit(errors==0?0:1);
        }
    }
}
