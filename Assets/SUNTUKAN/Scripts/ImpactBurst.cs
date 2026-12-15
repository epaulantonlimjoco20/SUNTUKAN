using UnityEngine;

namespace Suntukan
{
    // Tiny procedural pixel flash; fighter and stage artwork still comes from the supplied sheets.
    public sealed class ImpactBurst : MonoBehaviour
    {
        static Sprite pixel;
        SpriteRenderer[] fragments;
        float life, size;
        Color accent;
        public static void Create(Vector3 position, Color color, float scale)
        {
            var obj = new GameObject("Pixel Impact"); obj.transform.position = position;
            var burst = obj.AddComponent<ImpactBurst>(); burst.accent = color; burst.size = scale;
        }
        void Awake()
        {
            if (pixel == null)
            {
                var texture = new Texture2D(8, 8, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                var colors = new Color[64]; for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
                texture.SetPixels(colors); texture.Apply();
                pixel = Sprite.Create(texture, new Rect(0,0,8,8), new Vector2(.5f,.5f), 8);
            }
            fragments = new SpriteRenderer[6];
            for (int i=0;i<fragments.Length;i++)
            {
                var part=new GameObject("Spark");part.transform.SetParent(transform,false);
                var sr=part.AddComponent<SpriteRenderer>();sr.sprite=pixel;sr.sortingOrder=20;
                fragments[i]=sr;
            }
        }
        void Update()
        {
            life += Time.deltaTime;
            for(int i=0;i<fragments.Length;i++)
            {
                float a=i*Mathf.PI*2f/fragments.Length;
                fragments[i].transform.localPosition=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*life*3f*size;
                fragments[i].transform.localScale=Vector3.one*Mathf.Max(.04f,(.16f-life*.27f)*size);
                fragments[i].color=new Color(accent.r,accent.g,accent.b,1-life/.36f);
            }
            if(life>.36f) Destroy(gameObject);
        }
    }
}
