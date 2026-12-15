using System;
using UnityEngine;

namespace Suntukan
{
    public sealed class StageRuntime : MonoBehaviour
    {
        public StageData data { get; private set; }
        public float floor { get; private set; }
        public bool environmentalEnabled { get; private set; }
        public bool changed { get; private set; }
        public string eventMessage { get; private set; }
        public float eventUntil { get; private set; }
        SpriteRenderer backdrop;
        SpriteRenderer upperSky, lowerVoid;
        public Bounds ArtworkBounds => backdrop!=null?backdrop.bounds:new Bounds(Vector3.zero,new Vector3(20,12,1));
        public bool HasManholes => data.artwork != null && data.artwork.name.Contains("SunsetManholePlaza");
        public float ManholeCenter(bool leftSide) => ArtworkBounds.center.x + ArtworkBounds.size.x * (leftSide ? -.3773f : .3773f);
        public float ManholeRadius => ArtworkBounds.size.x * .071f;
        public bool InsideManhole(float x) => HasManholes &&
            (Mathf.Abs(x-ManholeCenter(true)) <= ManholeRadius || Mathf.Abs(x-ManholeCenter(false)) <= ManholeRadius);
        EdgeCollider2D floorCollider;
        float left, right;
        public void Initialize(StageData selected, bool environmental)
        {
            data = selected; environmentalEnabled = environmental;
            floor = selected.floorHeight; left = selected.leftBoundary; right = selected.rightBoundary;
            changed = false; eventMessage = ""; eventUntil = 0;
            var visual = transform.Find("Original Stage Artwork");
            if (visual == null) { visual = new GameObject("Original Stage Artwork").transform; visual.SetParent(transform,false); }
            backdrop = visual.GetComponent<SpriteRenderer>();
            if (backdrop == null) backdrop=visual.gameObject.AddComponent<SpriteRenderer>();
            backdrop.sprite = selected.artwork;
            backdrop.sortingOrder = -10;
            backdrop.color = selected.artwork != null && selected.artwork.name.Contains("OpenEdgeStage") ? Color.white : new Color(.76f,.79f,.85f,1);
            if (HasManholes) backdrop.color = Color.white;
            if (selected.music != null)
            {
                var music = gameObject.AddComponent<AudioSource>();
                music.clip = selected.music; music.loop = true; music.playOnAwake = false; music.volume=VoiceSettingsManager.Music;gameObject.AddComponent<VoiceMusicVolume>();music.Play();
            }
            if (selected.artwork != null)
            {
                ComposeArtwork();
            }
            var floorObj = new GameObject("Arena Floor");
            floorObj.transform.SetParent(transform, true);
            floorObj.transform.position = Vector3.zero;
            floorObj.transform.localScale = Vector3.one;
            floorCollider = floorObj.AddComponent<EdgeCollider2D>();
            UpdateFloorCollider();
            floorCollider.isTrigger = true;
        }
        public void ResetRound()
        {
            floor = data.floorHeight; left = data.leftBoundary; right = data.rightBoundary;
            changed = false; eventMessage = ""; if (backdrop != null) { backdrop.color = data.artwork != null && data.artwork.name.Contains("OpenEdgeStage") ? Color.white : new Color(.76f,.79f,.85f,1); backdrop.sprite = data.artwork; ComposeArtwork(); } UpdateFloorCollider();
        }
        void UpdateFloorCollider()
        {
            if (floorCollider != null) floorCollider.points = new[] { new Vector2(left, floor), new Vector2(right, floor) };
        }
        public void Constrain(FighterController fighter)
        {
            if (fighter == null || fighter.fallen) return;
            float x = fighter.transform.position.x;
            if (x >= left && x <= right) return;
            if (data.feature == StageFeature.RingOut && environmentalEnabled && fighter.health > 0 && ((x < left && data.hazardLeft) || (x > right && data.hazardRight)))
            {
                fighter.EnvironmentalKO();
                ShowEvent("RING OUT!");
                return;
            }
            float constrained = Mathf.Clamp(x, left, right);
            fighter.transform.position = new Vector3(constrained, fighter.transform.position.y, 0);
        }
        public void ReactToHit(FighterController target, AttackSpec attack, FighterController[] fighters)
        {
            if (changed || attack.knockback < 5f) return;
            float x = target.transform.position.x;
            if (data.transitionArtwork != null && data.feature == StageFeature.WallBreak && ((data.breakRightWall && x > right - 1.1f) || (data.breakLeftWall && x < left + 1.1f)))
            {
                Transition(fighters, "WALL BREAK!");
            }
            else if (data.feature == StageFeature.WallBounce && (x > right - 1.1f || x < left + 1.1f))
            {
                target.BounceFromWall(); ShowEvent("WALL BOUNCE!");
            }
            else if (data.transitionArtwork != null && data.feature == StageFeature.FloorBreak && Mathf.Abs(x) < data.breakThreshold)
            {
                Transition(fighters, "FLOOR BREAK!");
            }
        }
        public void ShowEvent(string message) { eventMessage = message; eventUntil = Time.unscaledTime + 1.6f; }
        public static float ArtworkHeight(StageData stage)=>Mathf.Max(11.65f,9.75f/Mathf.Clamp(stage.sourceGroundY,.2f,.95f));
        void ComposeArtwork()
        {
            if (backdrop == null || backdrop.sprite == null) return;
            if (HasManholes)
            {
                // The supplied 16:9 plaza already includes its sky, floor and openings.
                const float plazaHeight = 11.1f;
                float plazaScale = plazaHeight / backdrop.sprite.bounds.size.y;
                backdrop.transform.localScale = new Vector3(plazaScale,plazaScale,1);
                backdrop.transform.localPosition = new Vector3(0,floor+(data.sourceGroundY-.5f)*plazaHeight,0);
                backdrop.color = Color.white;
                return;
            }
            if (backdrop.sprite.name.Contains("OpenEdgeStage"))
            {
                // The approved panoramic map is wide and shallow. Match its
                // platform lip to the stage floor without stretching the art.
                float width = 20.7f;
                float scaleByWidth = width / backdrop.sprite.bounds.size.x;
                float panoramaHeight = backdrop.sprite.bounds.size.y * scaleByWidth;
                backdrop.transform.localScale = new Vector3(scaleByWidth,scaleByWidth,1);
                backdrop.transform.localPosition = new Vector3(0,floor-(.135f-.5f)*panoramaHeight,0);
                ExtendOfficialSky(panoramaHeight);
                return;
            }
            float ground=Mathf.Clamp(data.sourceGroundY,.2f,.95f);
            float height = ArtworkHeight(data);
            float scale = height/backdrop.sprite.bounds.size.y;
            backdrop.transform.localScale = new Vector3(scale,scale,1);
            backdrop.transform.localPosition = new Vector3(0,floor+(ground-.5f)*height,0);
        }
        void ExtendOfficialSky(float panoramaHeight)
        {
            var texture=backdrop.sprite.texture;
            if(upperSky==null)
            {
                var sky=new GameObject("Langit mula sa opisyal na larangan");
                sky.transform.SetParent(transform,false);
                upperSky=sky.AddComponent<SpriteRenderer>();
                // Reuse the clear-sky band of the approved map. Flipping it
                // puts blue sky at the seam and clouds higher in the frame.
                upperSky.sprite=Sprite.Create(texture,new Rect(550,texture.height-90,350,90),
                    new Vector2(.5f,.5f),100f,0,SpriteMeshType.FullRect);
                upperSky.flipY=true;upperSky.sortingOrder=-11;
            }
            float top=backdrop.transform.localPosition.y+panoramaHeight*.5f;
            float skyHeight=5.2f;
            upperSky.transform.localScale=new Vector3(24f/upperSky.sprite.bounds.size.x,
                skyHeight/upperSky.sprite.bounds.size.y,1);
            upperSky.transform.localPosition=new Vector3(0,top+skyHeight*.5f-.01f,0);
            if(lowerVoid==null)
            {
                var extension=new GameObject("Karugtong ng opisyal na larangan");
                extension.transform.SetParent(transform,false);
                lowerVoid=extension.AddComponent<SpriteRenderer>();
                // Mirror the actual bottom pixels so the platform and clouds
                // continue below the camera instead of ending in a flat band.
                lowerVoid.sprite=Sprite.Create(texture,new Rect(0,0,texture.width,48),
                    new Vector2(.5f,.5f),100f,0,SpriteMeshType.FullRect);
                lowerVoid.flipY=true;
                lowerVoid.sortingOrder=-11;
            }
            float bottom=backdrop.transform.localPosition.y-panoramaHeight*.5f;
            lowerVoid.transform.localScale=new Vector3(20.7f/lowerVoid.sprite.bounds.size.x,
                1.6f/lowerVoid.sprite.bounds.size.y,1);
            lowerVoid.transform.localPosition=new Vector3(0,bottom-.8f+.01f,0);
        }
        void Transition(FighterController[] fighters, string message)
        {
            changed = true; backdrop.sprite = data.transitionArtwork; floor = data.transitionFloor;
            ComposeArtwork();
            UpdateFloorCollider(); foreach (var f in fighters) f?.SetFloor(floor); ShowEvent(message);
        }
    }
}
