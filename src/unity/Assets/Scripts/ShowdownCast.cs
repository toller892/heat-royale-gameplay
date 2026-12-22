using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Portrait framing in metres, relative to the feet of a standing actor.
        const float PortraitY = 1.61f;
        const float PortraitHeight = .483f;
        const float PortraitYaw = -12f;

        const int CardsPerPage = 3;
        readonly RenderTexture[] portraits = new RenderTexture[CastCount];
        readonly int[] portraitNameSizes = new int[CastCount];
        readonly string[] castPages = new string[(CastCount + CardsPerPage - 1) / CardsPerPage];

        void InitPortraits()
        {
            // Use the selectable models themselves, independent of the bot lineup.
            for (int page = 0; page < castPages.Length; page++)
                castPages[page] = (page+1) + " / " + castPages.Length;
            var anchor = new Vector3(0, 60, 0);
            var cam = Art.Group(transform, "Cast portraits").gameObject.AddComponent<Camera>();
            cam.enabled = false;
            cam.orthographic = true;
            cam.aspect = 1f;
            cam.nearClipPlane = .1f;
            cam.farClipPlane = 4f;
            cam.allowHDR = false;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.clear;
            var active = RenderTexture.active;
            try
            {
                for (int i = 0; i < portraits.Length; i++)
                {
                    var root = cast[i].Root;
                    bool wasActive = root.gameObject.activeSelf;
                    var pos = root.localPosition;
                    var rot = root.localRotation;
                    try
                    {
                        // Include Summer's high bun and the sun pin on her open side.
                        // Capture the live rig, just like the other portrait cards.
                        bool summer=i==Roster.Summer;
                        bool duo=i==Roster.Ken||i==Roster.Bran;
                        cam.orthographicSize = (duo ? .529f : summer ? .508f : PortraitHeight)*.5f;
                        cam.transform.SetPositionAndRotation(anchor + new Vector3(0, duo ? 1.66f : summer ? 1.656f : PortraitY, -2), Quaternion.identity);
                        root.SetPositionAndRotation(anchor, Quaternion.Euler(0, 180f + (duo ? 9f : summer ? 7f : PortraitYaw), 0) * root.rotation);
                        if (!wasActive) root.gameObject.SetActive(true);
                        var image = new RenderTexture(192, 192, 16, RenderTextureFormat.ARGB32)
                        {
                            name = castNames[i] + " portrait",
                            antiAliasing = 4,
                            filterMode = FilterMode.Bilinear
                        };
                        portraits[i] = image;
                        image.Create();
                        cam.targetTexture = image;
                        cam.Render();
                    }
                    finally
                    {
                        if (!wasActive) root.gameObject.SetActive(false);
                        root.SetLocalPositionAndRotation(pos, rot);
                    }
                }
            }
            finally
            {
                cam.targetTexture = null;
                RenderTexture.active = active;
                Destroy(cam.gameObject);
            }
        }

        void ReleasePortraits()
        {
            foreach (var image in portraits)
            {
                if (!image) continue;
                image.Release();
                Destroy(image);
            }
        }

        // Measure once after InitUI has loaded the actual display fonts. Wide
        // capitals need more space than narrow ones even at the same length.
        int PortraitNameSize(int index)
        {
            if (portraitNameSizes[index]>0) return portraitNameSizes[index];
            string name=castNames[index];
            label.font=score;
            if (han) foreach (char c in name) if (c>0x2fff) { label.font=han; break; }
            var caption=new GUIContent(name);
            label.fontSize=25;
            while (label.fontSize>9 && label.CalcSize(caption).x>61) label.fontSize--;
            return portraitNameSizes[index]=label.fontSize;
        }

        bool PageArrow(float x,float y,int direction)
        {
            var rect=new Rect(x,y,34,26);
            bool over=rect.Contains(Event.current.mousePosition);
            Melt22(x,y,34,26,7,6,over);
            Color stroke=over ? claret22 : gold;
            if(Event.current.type==EventType.Repaint)
            {
                float cx=x+17+direction*2, cy=y+13;
                var before=GUI.matrix;
                Around(cx,cy,45);
                Tile(cx-(direction>0 ? 8 : 1.25f),cy-1.25f,9.25f,2.5f,stroke,1.25f);
                Tile(cx-1.25f,cy-(direction<0 ? 8 : 1.25f),2.5f,9.25f,stroke,1.25f);
                GUI.matrix=before;
            }
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }

        void CastPager(float x,float y,int page)
        {
            const float width=168;
            Tile(x,y,width,28,Op(claret22,.82f),8);
            Text(x,y,width,27,castPages[page],castPages.Length<100?18:13,snow,true);
            int step=0;
            if (PageArrow(x+1,y+1,-1)) step=-1;
            if (PageArrow(x+width-35,y+1,1)) step=1;
            if (step==0) return;
            // Keep the selected column when possible. The page is always
            // derived from castIndex, including after keyboard navigation.
            int nextPage=(page+step+castPages.Length)%castPages.Length;
            int target=nextPage*CardsPerPage+castIndex%CardsPerPage;
            ChooseCast(Mathf.Min(target,portraits.Length-1));
        }

        void QuickCast(float x,float y,float width,int slot,string key,string hint)
        {
            var rect=new Rect(x,y-1,width,27);
            bool hot=Over22(rect,hint);
            var tone=hot?gold:castTones[slot];
            Tile(x,y,width,24,Op(ink,.73f),6);
            Tile(x+2,y+2,18,20,tone,4);
            Text(x+2,y+1,18,20,key,14,ink,true);
            Text(x+20,y-1,width-20,24,castNames[slot],14,hot?gold:castIndex==slot?tone:snow,true);
            if(GUI.Button(rect,GUIContent.none,GUIStyle.none))ChooseCast(slot);
        }

        void CastChoices(float x, float y)
        {
            QuickCast(x,y,59,Roster.Bran,"B",T("Select BRAN   ·   B","选择 BRAN   ·   B"));
            QuickCast(x+63,y,51,Roster.Ken,"K",T("Select KEN   ·   K","选择 KEN   ·   K"));
            QuickCast(x+118,y,74,Roster.Summer,"S",T("Select SUMMER   ·   S","选择 SUMMER   ·   S"));
            int page=castIndex/CardsPerPage;
            bool paged=castPages.Length>1;
            if (paged) CastPager(x+196,y-2,page);
            for (int key = 0; key < 2; key++)
            {
                float kx = x+371+key*40;
                var keyRect = new Rect(kx,y,34,24);
                bool over = keyRect.Contains(Event.current.mousePosition);
                Melt22(kx,y,34,24,6,7,over);
                Text(kx,y-1,34,24,key == 0 ? "A" : "D",17,over?claret22:snow,true);
                if (GUI.Button(keyRect,GUIContent.none,GUIStyle.none))
                    ChooseCast((castIndex+portraits.Length+(key == 0 ? -1 : 1))%portraits.Length);
            }
            int first=page*CardsPerPage;
            int visible=Mathf.Min(CardsPerPage,portraits.Length-first);
            // Use the spare column on a two-card page for portrait tools.
            if(visible==2)
            {
                Tile(x+308,y+53,1,42,Op(pale,.27f));
                if(Icon22(x+327,y+51,45,19,T("Zoom","切换远近"),inspectTarget>.5f))
                    inspectTarget=inspectTarget>.5f?0:1;
                if(Icon22(x+384,y+51,45,17,T("Expressions   ·   C","表情预览   ·   C"),actingReel))
                    ToggleActing();
            }
            for (int slot=0; slot<visible; slot++)
            {
                int i=first+slot;
                var rect = new Rect(x+(visible==1?152:152*slot), y+36, 141, 76);
                bool active = castIndex == i;
                bool hover = rect.Contains(Event.current.mousePosition);
                float u = rect.x;
                float v = rect.y - (active ? 3 : hover ? 2 : 0);
                Color tone = castTones[i];
                Melt22(u,v,141,76,13,active?19:14,false,active,hover);
                if(active)Tile(u+3,v+3,135,70,Op(claret22,.49f),10);
                // The face gets its own pool of colour, independent of the
                // scene behind the selector or the currently previewed weapon.
                Tile(u+6,v+6,64,64,Color.Lerp(tone,snow,.18f),8);
                GUI.DrawTexture(new Rect(u+6,v+6,64,64),portraits[i],ScaleMode.StretchToFill,
                    true,0,Color.white,0,8);
                EmberText22(u+71,v+13,65,36,castNames[i],PortraitNameSize(i),active ? gold : snow);
                Tile(u+83,v+51,20,5,tone,2);
                Tile(u+105,v+51,10,5,castDetails[i],2);
                Tile(u+117,v+51,6,5,snow,2);
                if (active && Event.current.type==EventType.Repaint)
                {
                    float cx = u+63, cy = v+13;
                    Tile(cx-13,cy-13,26,26,ink,13);
                    Mark22(0,cx,cy,24+Mathf.Sin(lobbyTime*5)*1.4f,gold);
                }
                if (GUI.Button(rect,GUIContent.none,GUIStyle.none) && !active) ChooseCast(i);
            }
        }
    }
}
