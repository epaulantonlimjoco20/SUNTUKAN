using UnityEngine;

namespace Suntukan
{
    public sealed class SpecialProjectile : MonoBehaviour
    {
        static Sprite iceSprite;
        FighterController owner, target;
        AttackSpec attack;
        int direction;
        float origin;
        bool spent;
        public static void Launch(FighterController attacker, FighterController defender, AttackSpec spec)
        {
            var obj = new GameObject("Glacial Storm Shard");
            obj.transform.SetParent(attacker.transform.parent);
            obj.transform.position = attacker.transform.position + Vector3.up * 2.0f + Vector3.right * attacker.facing * .7f;
            var projectile = obj.AddComponent<SpecialProjectile>();
            projectile.owner = attacker; projectile.target = defender; projectile.attack = spec;
            projectile.direction = attacker.facing; projectile.origin = attacker.transform.position.x;
            projectile.MakeVisual();
        }
        void MakeVisual()
        {
            if (iceSprite == null)
            {
                var texture = new Texture2D(8,8,TextureFormat.RGBA32,false) { filterMode = FilterMode.Point };
                var pixels = new Color[64];
                for(int y=0;y<8;y++) for(int x=0;x<8;x++)
                    pixels[y*8+x] = Mathf.Abs(x-3.5f)+Mathf.Abs(y-3.5f)<4.7f ? new Color(.37f,.89f,1f) : Color.clear;
                texture.SetPixels(pixels);texture.Apply();
                iceSprite=Sprite.Create(texture,new Rect(0,0,8,8),new Vector2(.5f,.5f),8);
            }
            var renderer=gameObject.AddComponent<SpriteRenderer>();renderer.sprite=iceSprite;renderer.sortingOrder=12;
            transform.localScale=Vector3.one*.55f;
        }
        public void Tick(float dt)
        {
            if (spent) return;
            if (owner == null || target == null || owner.transform.parent == null) { Destroy(gameObject); return; }
            var director = owner.GetComponentInParent<MatchDirector>();
            if (director == null || director.phase != RoundPhase.Fighting) { Destroy(gameObject); return; }
            target = director.fighters[1-owner.slot];
            transform.position += Vector3.right * direction * dt * 9f;
            transform.Rotate(0,0,dt*210f);
            if (Mathf.Abs(transform.position.x-origin) > attack.range+.675f) { spent=true;target.VoiceEvaded(owner,attack);Destroy(gameObject); return; }
            float reach=(target.transform.position.x-origin)*direction;
            if (reach>=-.22f && reach<=attack.range+.675f && Mathf.Abs(transform.position.x-target.transform.position.x)<.55f &&
                Mathf.Abs(transform.position.y-target.HitboxCenterY)<1.15f && !target.fallen)
            {
                spent=true;target.ReceiveHit(owner,attack);
                Destroy(gameObject);
            }
        }
    }
}
