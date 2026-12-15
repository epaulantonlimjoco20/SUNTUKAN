#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Suntukan.Editor
{
    public static class ProjectBuilder
    {
        [Serializable] class ArtMetrics {public float standingPixels=0;public float[] previewUv=null;}
        [Serializable] class VictoryMetrics {public float[] previewUv=null;}
        const string Root = "Assets/SUNTUKAN";
        static readonly string[] Names = { "Draven", "Shinra", "Aegis", "Jade", "Gorath", "Titan", "Frost", "Senji" };
        static readonly string[] Descriptions = {
            "Grapple brawler — chains and overwhelming close combat.",
            "Phantom assassin — deception, speed and shadow strikes.",
            "Paladin knight — heavy blade and iron defense.",
            "Wind martial artist — agile precision and rapid kicks.",
            "Void beast — brutal dark-energy power.",
            "Beast wrestler — colossal strength and ground slams.",
            "Elemental mage — ice control and ranged pressure.",
            "Veteran master — precise strikes and vital-point timing."
        };
        static readonly string[] Specials = { "IRON SNARE", "SHADOW STEP", "DIVINE STRIKE", "GALE RUSH", "ABYSSAL ROAR", "MOUNTAIN BREAKER", "GLACIAL STORM", "EMPTY PALM" };
        static readonly string[] StageNames = { "Backstreet Brawl", "Grand Slam Stadium", "Eagle's Edge", "Last Train", "Deadwater", "Royal Opera", "Deep Blue", "Dustline Express", "Midnight Carnival", "Inferno's Crown" };
        static readonly string[] StageDescriptions = {
            "Rain-soaked backstreet. Close-quarters fighting under the city lights.",
            "Floodlit arena. Solid walls bounce fighters back.",
            "Mountain platform above the clouds. Both edges are deadly.",
            "Abandoned train station. Fight on the upper stone platform.",
            "Storm-battered cargo deck. Railings define a closed fighting arena.",
            "Gilded theater. A dramatic duel above the grand ballroom.",
            "Submerged observation chamber. Battle beneath the ocean.",
            "Desert rail yard. A dust-lit fight beside the freight train.",
            "Neon carnival. A midnight showdown on the midway.",
            "Lava bridge. A fall from either side ends the round."
        };
        static readonly StageFeature[] Features = {
            StageFeature.WallBreak, StageFeature.WallBounce, StageFeature.RingOut,
            StageFeature.FloorBreak, StageFeature.None, StageFeature.FloorBreak,
            StageFeature.WallBreak, StageFeature.WallBreak, StageFeature.WallBreak, StageFeature.RingOut
        };
        static readonly Color[] Colors = { new Color(1,.28f,.2f), new Color(.24f,.6f,1), new Color(1,.7f,.18f), new Color(.1f,1,.6f), new Color(.7f,.15f,1), new Color(1,.42f,.08f), new Color(.1f,.8f,1), new Color(1,.83f,.56f) };

        [MenuItem("SUNTUKAN/Rebuild Game Assets")]
        public static void Build()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode before rebuilding game assets.");
            try
            {
                AssetDatabase.Refresh();
                FirstOpenSetup.ConfigureReferenceArtwork();
                Directory.CreateDirectory(Root + "/AnimationsV5");
                ImportTextures();CombatSfxAssetImporter.Configure();
                AssetDatabase.Refresh();
                BuildFighters(); BuildStages(); BuildPrefabs(); BuildScene();
                AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
                VerifyBuiltContent();
                File.WriteAllText(Root + "/Resources/ContentVersion.txt", "12");
                AssetDatabase.Refresh();
                Debug.Log("SUNTUKAN content built: 8 fighters, 10 stages, prefabs, animations and scene.");
            }
            catch { throw; }
        }
        static void VerifyBuiltContent()
        {
            foreach (string name in Names)
            {
                var fighter = AssetDatabase.LoadAssetAtPath<FighterData>(Root + "/Resources/Fighters/" + name + ".asset");
                if (fighter == null || fighter.portrait == null || fighter.menuPortrait == null || fighter.rosterArtwork == null || fighter.victoryFrames == null || fighter.victoryFrames.Length!=3 || fighter.idle == null || fighter.idle.Length == 0)
                    throw new Exception("Fighter asset was not serialized correctly: " + name);
            }
            for (int i = 1; i <= StageNames.Length; i++)
            {
                var stage = AssetDatabase.LoadAssetAtPath<StageData>(Root + "/Resources/Stages/Stage" + i.ToString("00") + ".asset");
                if (stage == null || stage.artwork == null) throw new Exception("Stage asset was not serialized correctly: " + i);
            }
        }
        static void ImportTextures()
        {
            foreach (var sourcePath in Directory.GetFiles(Root + "/Art", "*.png", SearchOption.AllDirectories))
            {
                string path=sourcePath.Replace('\\','/');
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                bool revised=path.Contains("/FightersV5/") || ((path.Contains("/MotionV11/") || path.Contains("/VictoryV12/") || path.Contains("/CombatV18/")) && !path.Contains("/Sheets/"));
                bool readable=revised || path.Contains("/Fighters/");
                bool bodySprite=readable && !path.EndsWith("Portrait.png") && !path.EndsWith("Profile.png") && !path.Contains("SpecialArt");
                var before=new TextureImporterSettings();importer.ReadTextureSettings(before);
                Vector2 pivot=bodySprite?new Vector2(.5f,revised?(16f/288):.04f):new Vector2(.5f,.5f);
                int alignment=bodySprite?(int)SpriteAlignment.Custom:(int)SpriteAlignment.Center;
                int maxSize=path.Contains("/Stages/")?4096:2048;
                if(importer.textureType==TextureImporterType.Sprite && importer.spriteImportMode==SpriteImportMode.Single && importer.spritePixelsPerUnit==100 &&
                    before.spriteMeshType==SpriteMeshType.FullRect && before.spriteAlignment==alignment && before.spritePivot==pivot &&
                    importer.filterMode==FilterMode.Point && importer.textureCompression==TextureImporterCompression.Uncompressed && !importer.mipmapEnabled &&
                    importer.isReadable==readable && importer.maxTextureSize==maxSize && importer.npotScale==TextureImporterNPOTScale.None)continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100;
                var textureSettings = new TextureImporterSettings();
                importer.ReadTextureSettings(textureSettings);
                textureSettings.spriteMeshType = SpriteMeshType.FullRect;
                textureSettings.spriteAlignment = alignment;
                textureSettings.spritePivot = pivot;
                importer.SetTextureSettings(textureSettings);
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.isReadable = readable;
                importer.maxTextureSize = path.Contains("/Stages/") ? 4096 : 2048;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.SaveAndReimport();
            }
        }
        static Sprite[] MotionFrames(string name,string state)
        {
            string folder=Root+"/Art/MotionV11/"+name;int count=Directory.GetFiles(folder,state+"_*.png").Length;
            var result=new Sprite[count];for(int i=0;i<count;i++)result[i]=AssetDatabase.LoadAssetAtPath<Sprite>(folder+"/"+state+"_"+i.ToString("00")+".png");return result;
        }
        static Sprite[] CombatFrames(string name,string state,Sprite[] guard)
        {
            var poses=new Sprite[3];
            for(int i=0;i<poses.Length;i++)
            {
                string path=Root+"/Art/CombatV18/"+name+"/"+state+"_"+i.ToString("00")+".png";
                poses[i]=AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if(poses[i]==null)throw new Exception("Missing CombatV18 sprite: "+path);
            }
            if(name=="Jade" && state=="Kick")return new[]{guard[0],poses[1],poses[2],poses[2],poses[1],guard[guard.Length-1]};
            return new[]{guard[0],poses[0],poses[1],poses[1],poses[2],guard[guard.Length-1]};
        }
        static Sprite[] VictoryFrames(string name)
        {
            var frames=new Sprite[3];
            for(int i=0;i<3;i++)frames[i]=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/Art/VictoryV12/"+name+"/Victory_"+i.ToString("00")+".png");
            foreach(var frame in frames)if(frame==null)throw new Exception("Missing victory frame for "+name);
            return frames;
        }
        static Sprite[] Frames(string name, string state)
        {
            int count = Directory.GetFiles(Root+"/Art/FightersV5/"+name,state+"_*.png").Length;
            var frames = new Sprite[count];
            for (int n = 0; n < count; n++)
                frames[n] = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/FightersV5/" + name + "/" + state + "_" + n.ToString("00") + ".png");
            return frames;
        }
        static AnimationClip MakeClip(string name, string state, Sprite[] sprites, float fps)
        {
            string path = Root + "/AnimationsV5/" + name + "_" + state + ".anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null) { clip = new AnimationClip { name = name + "_" + state }; AssetDatabase.CreateAsset(clip, path); }
            clip.frameRate = fps;
            bool looping = state == "Idle" || state == "Walk" || state == "Block" || state == "Crouch";
            clip.wrapMode = looping ? WrapMode.Loop : WrapMode.ClampForever;
            var serializedClip = new SerializedObject(clip);
            var loopTime = serializedClip.FindProperty("m_AnimationClipSettings.m_LoopTime");
            if (loopTime != null) { loopTime.boolValue = looping; serializedClip.ApplyModifiedPropertiesWithoutUndo(); }
            var keys = new ObjectReferenceKeyframe[sprites.Length + 1];
            for (int i = 0; i < sprites.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[i] };
            keys[sprites.Length] = new ObjectReferenceKeyframe { time = sprites.Length / fps, value = sprites[sprites.Length - 1] };
            AnimationUtility.SetObjectReferenceCurve(clip, new EditorCurveBinding { path = "", type = typeof(SpriteRenderer), propertyName = "m_Sprite" }, keys);
            return clip;
        }
        static RuntimeAnimatorController Controller(string name, FighterData data)
        {
            string path = Root + "/AnimationsV5/" + name + ".controller";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            var machine = controller.layers[0].stateMachine;
            foreach (var stateName in new[] { "Idle", "Walk", "Dash", "Punch", "PunchAlt", "HeavyPunch", "Hurt", "KO", "Jump", "Crouch", "CrouchRise", "CrouchBlock", "CrouchHurt", "Kick", "Block", "Knockdown", "GetUp", "Grab", "Special", "Ultimate", "TagEntrance", "TagExit", "Assist", "Victory", "Defeat", "EnvironmentalFall", "JumpAttack", "CrouchAttack" })
            {
                Sprite[] frames=data.FramesForState(stateName);
                var motion = MakeClip(name, stateName, frames, stateName == "Walk" ? 15 : stateName == "Idle" ? 7 : 12);
                AnimatorState state = null;
                foreach (var existing in machine.states) if (existing.state.name == stateName) state = existing.state;
                if (state == null) state = machine.AddState(stateName);
                state.motion = motion;
                if (stateName == "Idle") machine.defaultState = state;
            }
            EditorUtility.SetDirty(controller);
            return controller;
        }
        static void BuildFighters()
        {
            for (int i = 0; i < Names.Length; i++)
            {
                string name = Names[i]; string path = Root + "/Resources/Fighters/" + name + ".asset";
                var data = AssetDatabase.LoadAssetAtPath<FighterData>(path);
                if (data == null)
                {
                    if (File.Exists(path)) AssetDatabase.DeleteAsset(path); // replace an invalid first-import asset
                    data = ScriptableObject.CreateInstance<FighterData>(); AssetDatabase.CreateAsset(data, path);
                }
                data.fighterName = name.ToUpperInvariant(); data.description = Descriptions[i]; data.accent = Colors[i];
                data.portrait = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/FightersV5/" + name + "/Portrait.png");
                data.menuPortrait = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/Fighters/" + name + "/Portrait.png");
                data.rosterArtwork=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/Art/RosterV12/"+name.ToLowerInvariant()+".png");
                data.victoryFrames=VictoryFrames(name);
                var victoryMetrics=JsonUtility.FromJson<VictoryMetrics>(File.ReadAllText(Root+"/Art/VictoryV12/"+name+"/Metrics.json"));
                data.victoryPreviewUv=new Rect(victoryMetrics.previewUv[0],victoryMetrics.previewUv[1],victoryMetrics.previewUv[2],victoryMetrics.previewUv[3]);
                data.profileArtwork = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/FightersV5/" + name + "/Profile.png");
                data.specialArtwork = data.profileArtwork;
                data.specialFrames=Frames(name,"Special");data.guardFrames=Frames(name,"Guard");
                var metrics=JsonUtility.FromJson<ArtMetrics>(File.ReadAllText(Root+"/Art/FightersV5/"+name+"/Metrics.json"));
                data.artVersion=5;data.standingPixels=metrics.standingPixels;
                data.previewUv=new Rect(metrics.previewUv[0],metrics.previewUv[1],metrics.previewUv[2],metrics.previewUv[3]);
                data.idle = Frames(name,"Idle"); data.walk = Frames(name,"Walk"); data.punch = Frames(name,"Punch"); data.hurt = Frames(name,"Hurt"); data.ko = Frames(name,"KO");
                data.punch=MotionFrames(name,"Punch");data.crouchFrames=MotionFrames(name,"Crouch");data.crouchAttackFrames=MotionFrames(name,"CrouchAttack");data.motionVersion=11;
                data.alternatePunch=CombatFrames(name,"Alternate",data.punch);
                data.kickFrames=CombatFrames(name,"Kick",data.punch);
                data.getUpFrames=(Sprite[])data.ko.Clone();Array.Reverse(data.getUpFrames);
                data.jumpFrames=new[]{data.walk[Mathf.Min(2,data.walk.Length-1)]};
                if (data.portrait == null || data.specialArtwork == null) throw new Exception("Missing portrait or special artwork for " + name);
                foreach (var set in new[] { data.idle, data.walk, data.punch, data.hurt, data.ko,data.specialFrames,data.guardFrames })
                    foreach (var frame in set) if (frame == null) throw new Exception("Missing animation frame for " + name);
                data.specialStyle = (SpecialStyle)i; data.specialName = Specials[i];
                data.ultimateName = new[] { "IRON SNARE / FINAL SLAM", "SHADOW STEP / FINAL STRIKE", "DIVINE STRIKE / JUDGMENT", "GALE RUSH / CYCLONE", "ABYSSAL ROAR / VOID BURST", "MOUNTAIN BREAKER / EARTHSHOCK", "GLACIAL STORM / DEEP FREEZE", "EMPTY PALM / FINAL IMPACT" }[i];
                data.visualHeight = i == 4 ? 4.65f : i == 5 ? 4.5f : i == 2 ? 4.45f : i == 3 ? 4.2f : 4.3f;
                data.moveSpeed=FighterBalance.MoveSpeed;data.jumpSpeed=FighterBalance.JumpSpeed;data.maxHealth=FighterBalance.Health;
                data.attacks=FighterBalance.Attacks();
                data.animatorController=Controller(name,data);
                data.assistAttack = data.GetAttack(AttackKind.Special);
                data.assistAttack.damage *= .5f; data.assistAttack.startup = .13f;
                data.assistAttack.active = .22f; data.assistAttack.recovery = .28f;
                EditorUtility.SetDirty(data);
            }
        }
        static void BuildStages()
        {
            string[] files = Array.ConvertAll(Directory.GetFiles(Root + "/Art/Stages", "*.png"), p=>p.Replace('\\','/')); Array.Sort(files, StringComparer.Ordinal);
            for (int i = 0; i < StageNames.Length; i++)
            {
                string path = Root + "/Resources/Stages/Stage" + (i + 1).ToString("00") + ".asset";
                var data = AssetDatabase.LoadAssetAtPath<StageData>(path);
                if (data == null)
                {
                    if (File.Exists(path)) AssetDatabase.DeleteAsset(path); // replace an invalid first-import asset
                    data = ScriptableObject.CreateInstance<StageData>(); AssetDatabase.CreateAsset(data, path);
                }
                data.stageName = StageNames[i].ToUpperInvariant(); data.atmosphere = StageDescriptions[i];
                data.artwork = AssetDatabase.LoadAssetAtPath<Sprite>(files[i]); data.preview = data.artwork;
                if (data.artwork == null) throw new Exception("Missing stage artwork: " + files[i]);
                data.feature = Features[i]; data.floorHeight = -3.15f;
                data.sourceGroundY = new[] { .85f,.85f,.68f,.40f,.85f,.50f,.85f,.85f,.85f,.60f }[i];
                if ((data.feature == StageFeature.WallBreak || data.feature == StageFeature.FloorBreak) && data.transitionArtwork == null) data.feature = StageFeature.None;
                // Preserve each source-art edge's position as the background is uniformly reframed.
                float originalHeight=Mathf.Max(9,(4.5f-data.floorHeight)/data.sourceGroundY);
                float compositionScale=StageRuntime.ArtworkHeight(data)/originalHeight;
                float edge=(data.SupportsEnvironmentalKO?5.9f:5.35f)*compositionScale;
                data.leftBoundary=-edge;data.rightBoundary=edge;
                data.breakThreshold = i == 5 ? 5.0f : 2.6f;
                data.breakLeftWall = false; data.breakRightWall = data.feature == StageFeature.WallBreak;
                EditorUtility.SetDirty(data);
            }
        }
        static void BuildPrefabs()
        {
            var fighter = new GameObject("Fighter"); fighter.AddComponent<Rigidbody2D>(); fighter.AddComponent<CapsuleCollider2D>(); fighter.AddComponent<FighterController>();
            var visual = new GameObject("Visual"); visual.transform.SetParent(fighter.transform, false); visual.AddComponent<SpriteRenderer>(); visual.AddComponent<Animator>();
            PrefabUtility.SaveAsPrefabAsset(fighter, Root + "/Resources/Fighter.prefab"); UnityEngine.Object.DestroyImmediate(fighter);
            var stage = new GameObject("Stage"); stage.AddComponent<StageRuntime>();
            PrefabUtility.SaveAsPrefabAsset(stage, Root + "/Resources/Stage.prefab"); UnityEngine.Object.DestroyImmediate(stage);
        }
        static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Main Camera"); cam.tag = "MainCamera"; var camera = cam.AddComponent<Camera>(); cam.AddComponent<AudioListener>(); camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.015f,.02f,.03f);camera.orthographic = true; camera.orthographicSize = 4.5f; cam.transform.position = new Vector3(0,0,-10);
            var preview = new GameObject("Editor Preview");
            var backdrop = new GameObject("Main Menu Artwork Preview"); backdrop.transform.SetParent(preview.transform);
            var renderer = backdrop.AddComponent<SpriteRenderer>();
            renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Resources/UI/MainMenuPreview.png");
            if(renderer.sprite==null)renderer.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Resources/UI/MainMenu.png");
            if (renderer.sprite == null) throw new Exception("Import Resources/UI/MainMenu.png as a Sprite before building the menu scene.");
            renderer.sortingOrder = -10;
            if (renderer.sprite != null)
            {
                var size = renderer.sprite.bounds.size;
                backdrop.transform.localScale = new Vector3(16f / size.x, 9f / size.y, 1);
            }
            preview.AddComponent<MenuEditorPreview>();
            var game = new GameObject("SUNTUKAN Game"); game.AddComponent<SuntukanGame>();
            EditorSceneManager.SaveScene(scene, Root + "/Scenes/SUNTUKAN.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Root + "/Scenes/SUNTUKAN.unity", true) };
            PlayerSettings.productName = "SUNTUKAN";
            PlayerSettings.companyName = "SUNTUKAN";
            PlayerSettings.defaultScreenWidth = 1920; PlayerSettings.defaultScreenHeight = 1080;
            Time.fixedDeltaTime = 1f / 60;
            // The Input System package has already enabled the modern input backend.
            // Unity 6 no longer accepts activeInputHandler through SetPropertyInt.
        }
    }
}
#endif
