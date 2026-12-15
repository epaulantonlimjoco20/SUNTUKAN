using UnityEngine;

namespace Suntukan
{
    // World-space contact cue; does not alter the supplied environment artwork.
    public sealed class FighterGrounding : MonoBehaviour
    {
        static Sprite ellipse;
        FighterController fighter;
        SpriteRenderer shadow;
        Transform shadowRoot;
        public void Initialize(FighterController owner)
        {
            fighter=owner;
            if(ellipse==null)
            {
                var texture=new Texture2D(64,16,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};var colors=new Color[64*16];
                for(int y=0;y<16;y++)for(int x=0;x<64;x++)
                {
                    float distance=Mathf.Pow((x-31.5f)/31.5f,2)+Mathf.Pow((y-7.5f)/7.5f,2);
                    colors[y*64+x]=new Color(0,0,0,distance<.65f?.42f:distance<1?.2f:0);
                }
                texture.SetPixels(colors);texture.Apply();ellipse=Sprite.Create(texture,new Rect(0,0,64,16),new Vector2(.5f,.5f),32);
            }
            shadowRoot=new GameObject("Ground contact").transform;shadowRoot.SetParent(transform,false);
            shadow=shadowRoot.gameObject.AddComponent<SpriteRenderer>();shadow.sprite=ellipse;shadow.sortingOrder=2;
        }
        void LateUpdate()
        {
            if(fighter==null || shadow==null)return;
            var match=fighter.GetComponentInParent<MatchDirector>();if(match==null)return;
            float air=Mathf.Max(0,transform.position.y-match.stage.floor);
            shadow.enabled=!fighter.fallen;shadowRoot.position=new Vector3(transform.position.x,match.stage.floor+.02f,0);
            shadowRoot.localScale=new Vector3(Mathf.Clamp(1-air*.08f,.65f,1),.32f,1);
            shadow.color=new Color(1,1,1,Mathf.Clamp01(1-air*.18f));
        }
    }
}
