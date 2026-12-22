using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        Material metal22,titlePaint22,actionPaint22;
        Texture2D letters22,actions22;
        static readonly int BoxID22=Shader.PropertyToID("_Box22");
        static readonly int StateID22=Shader.PropertyToID("_State22");
        static readonly int RowID22=Shader.PropertyToID("_Row22");
        readonly Color claret22=Art.Tint("45101B"),toffee22=Art.Tint("FFAD41");

        void InitMelt22()
        {
            metal22=new Material(Resources.Load<Shader>("MoltenUI22"));
            titlePaint22=new Material(Resources.Load<Shader>("MoltenTitle22"));
            letters22=Resources.Load<Texture2D>("MoltenLetters22");
            actions22=Resources.Load<Texture2D>("MoltenAction22");
            actionPaint22=new Material(Resources.Load<Shader>("MoltenAction22"));
        }
        void DisposeMelt22()
        {
            if(metal22)Destroy(metal22);
            if(titlePaint22)Destroy(titlePaint22);
            if(actionPaint22)Destroy(actionPaint22);
        }
        // IMGUI measures in reference pixels. Bake in the welcome slide as
        // well as window scale. The actual controls keep their original Rect.
        void Paint22(Rect area,Texture image,Material paint)
        {
            var matrix=GUI.matrix;
            var pos=matrix.MultiplyPoint3x4(area.position);
            var size=matrix.MultiplyVector(area.size);
            GUI.matrix=Matrix4x4.identity;
            Graphics.DrawTexture(new Rect(pos.x,pos.y,size.x,size.y),image,paint);
            GUI.matrix=matrix;
        }
        void Melt22(float x,float y,float width,float height,float radius,float run,
                    bool golden=false,bool focus=false,bool over=false)
        {
            if(Event.current.type!=EventType.Repaint)return;
            // Phase depends on menu position, never on pointer movement.
            float seed=Mathf.Repeat(.101f*x+.271f*y,64);
            metal22.SetVector(BoxID22,new Vector4(width,height,radius,run));
            metal22.SetVector(StateID22,new Vector4(golden?1:0,focus?1:over?.78f:0,seed,over?1:0));
            Paint22(new Rect(x-7,y-7,width+14,height+14+run),Texture2D.whiteTexture,metal22);
        }
        void EmberTitle22(float x,float y)
        {
            metal22.SetVector(StateID22,new Vector4(-1,0,0,0));
            Paint22(new Rect(0,0,W*.75f,H),Texture2D.whiteTexture,metal22);
            if(!DrawDestination221(x,y))
                Paint22(new Rect(x+41,y-12,363,188),letters22,titlePaint22);
        }
        void ActionLabel22(float x,float y,bool play)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(!actions22){
                Text(x,y,140,54,play?T("PLAY","开始游戏"):T("ARMORY","武器库"),
                    play?26:21,play?claret22:snow,true,TextAnchor.MiddleLeft);
                return;
            }
            actionPaint22.SetFloat(RowID22,(play?0:2)+(Zh?0:1));
            Paint22(new Rect(x,y,140,54),actions22,actionPaint22);
        }
        void EmberText22(float x,float y,float w,float h,string text,int px,Color color)
        {
            if(Event.current.type!=EventType.Repaint)return;
            Text(x,y+1.6f,w,h,text,px,Op(claret22,.85f),true);
            if(color==gold)Text(x,y+.78f,w,h,text,px,Op(toffee22,.48f),true);
            Text(x,y,w,h,text,px,color,true);
        }
    }
}
