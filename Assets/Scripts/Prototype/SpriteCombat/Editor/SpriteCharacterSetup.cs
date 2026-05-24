using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Menu: BWN ??Prototype ??Setup Character - Seoha / Irin
// Slices each state sheet into 4 frames (auto-detects frame width),
// builds AnimationClips, and creates an AnimatorController with
// Idle / Walk / Attack / Hit / Die states.
// Prefers the Transparent/ subfolder; falls back to srcDir.
namespace Prototype.SpriteCombat.Editor
{
    public static class SpriteCharacterSetup
    {
        const float FrameRate          = 8f;
        const float TargetWorldHeight  = 1.92f;   // normal operator height in world units

        static readonly string[] States = { "idle_4f", "walk_4f", "attack_4f", "hit_4f", "die_4f", "skill_s1_precision_snipe_4f", "skill_s2_linear_pierce_4f", "skill_ult_white_night_aimline_4f" };

        const string PrefabDir = "Assets/Prefabs/Prototype";

        readonly struct Config
        {
            public readonly string srcDir;
            public readonly string prefix;
            public readonly string animPrefix;
            public readonly string prefabPath;

            public Config(string srcDir, string prefix, string animPrefix, string prefabPath)
            {
                this.srcDir     = srcDir;
                this.prefix     = prefix;
                this.animPrefix = animPrefix;
                this.prefabPath = prefabPath;
            }
        }

        [MenuItem("BWN/Prototype/Setup Character - Seoha")]
        public static void SetupSeoha() => Setup(SeohaConfig());

        [MenuItem("BWN/Prototype/Setup Character - Irin")]
        static void SetupIrin() => Setup(IrinConfig());

        [MenuItem("BWN/Prototype/Setup Character - Soa")]
        static void SetupSoa() => Setup(SoaConfig());

        [MenuItem("BWN/Prototype/Setup Enemy - ChairFigure")]
        static void SetupChairFigure() => Setup(ChairFigureConfig());

        [MenuItem("BWN/Prototype/Wire Prefab - Seoha")]
        static void WireSeoha()
        {
            var cfg      = SeohaConfig();
            string transparent = cfg.srcDir + "/Transparent";
            string spriteDir   = AssetDatabase.IsValidFolder(transparent) ? transparent : cfg.srcDir;
            string ctrlPath    = $"{spriteDir}/{cfg.animPrefix}Animator.controller";
            AssetDatabase.Refresh();
            WirePrefab(cfg, spriteDir, ctrlPath);
        }

        [MenuItem("BWN/Prototype/Wire Prefab - Irin")]
        static void WireIrin()
        {
            var cfg      = IrinConfig();
            string transparent = cfg.srcDir + "/Transparent";
            string spriteDir   = AssetDatabase.IsValidFolder(transparent) ? transparent : cfg.srcDir;
            string ctrlPath    = $"{spriteDir}/{cfg.animPrefix}Animator.controller";
            AssetDatabase.Refresh();
            WirePrefab(cfg, spriteDir, ctrlPath);
        }

        [MenuItem("BWN/Prototype/Wire Enemy - ChairFigure")]
        static void WireChairFigure()
        {
            var cfg      = ChairFigureConfig();
            string transparent = cfg.srcDir + "/Transparent";
            string spriteDir   = AssetDatabase.IsValidFolder(transparent) ? transparent : cfg.srcDir;
            string ctrlPath    = $"{spriteDir}/{cfg.animPrefix}Animator.controller";
            AssetDatabase.Refresh();
            WirePrefab(cfg, spriteDir, ctrlPath);
        }

        [MenuItem("BWN/Prototype/Wire Prefab - Soa")]
        static void WireSoa()
        {
            var cfg      = SoaConfig();
            string transparent = cfg.srcDir + "/Transparent";
            string spriteDir   = AssetDatabase.IsValidFolder(transparent) ? transparent : cfg.srcDir;
            string ctrlPath    = $"{spriteDir}/{cfg.animPrefix}Animator.controller";
            AssetDatabase.Refresh();
            WirePrefab(cfg, spriteDir, ctrlPath);
        }

        static Config SeohaConfig() => new Config(
            "Assets/Art/Characters/Seoha/SpritePrototype", "seoha_", "Seoha",
            PrefabDir + "/SeohaDummy.prefab");

        static Config IrinConfig() => new Config(
            "Assets/Art/Characters/Irin", "Irin_", "Irin",
            PrefabDir + "/IrinDummy.prefab");

        static Config SoaConfig() => new Config(
            "Assets/Art/Characters/Soa", "soa_", "Soa",
            PrefabDir + "/SoaDummy.prefab");

        static Config ChairFigureConfig() => new Config(
            "Assets/Art/Enemies/ChairFigure/SpritePrototype", "chair-figure_", "ChairFigure",
            PrefabDir + "/EnemyDummy.prefab");

        // ?? Core ??????????????????????????????????????????????????????????????

        static void Setup(Config cfg)
        {
            string transparentDir = cfg.srcDir + "/Transparent";
            string spriteDir = AssetDatabase.IsValidFolder(transparentDir) ? transparentDir : cfg.srcDir;

            // Compute PPU from the idle sheet's frame height so world height = TargetWorldHeight
            // at localScale (1,1,1). Works for any sheet size (887px Seoha ??462, 1024px Irin ??533).
            int ppu = ComputePPU(spriteDir, cfg.prefix + "idle_4f");

            int sliced = 0;
            foreach (string state in States)
            {
                if (SliceSheet(spriteDir, cfg.prefix + state, ppu))
                    sliced++;
            }

            if (sliced == 0)
            {
                Debug.LogError($"[BWN] No sheets found in {spriteDir}. Run white bg removal first.");
                return;
            }

            var idle   = MakeClip(spriteDir, cfg.animPrefix, "Idle",   cfg.prefix + "idle_4f",   loop: true);
            var walk   = MakeClip(spriteDir, cfg.animPrefix, "Walk",   cfg.prefix + "walk_4f",   loop: true);
            var attack = MakeClip(spriteDir, cfg.animPrefix, "Attack", cfg.prefix + "attack_4f", loop: false);
            var hit    = MakeClip(spriteDir, cfg.animPrefix, "Hit",    cfg.prefix + "hit_4f",    loop: false);
            var die    = MakeClip(spriteDir, cfg.animPrefix, "Die",    cfg.prefix + "die_4f",    loop: false);
            var skill0 = MakeClip(spriteDir, cfg.animPrefix, "Skill0", cfg.prefix + "skill_s1_precision_snipe_4f", loop: false);
            var skill1 = MakeClip(spriteDir, cfg.animPrefix, "Skill1", cfg.prefix + "skill_s2_linear_pierce_4f", loop: false);
            var ult    = MakeClip(spriteDir, cfg.animPrefix, "Ultimate", cfg.prefix + "skill_ult_white_night_aimline_4f", loop: false);

            if (idle == null || walk == null || attack == null)
            {
                Debug.LogError("[BWN] Core clip creation failed ??check console above.");
                return;
            }

            string ctrlPath = $"{spriteDir}/{cfg.animPrefix}Animator.controller";
            BuildAnimatorController(ctrlPath, cfg.animPrefix, idle, walk, attack, hit, die, skill0, skill1, ult);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            WirePrefab(cfg, spriteDir, ctrlPath);

            Debug.Log($"[BWN] {cfg.animPrefix} setup done. Sprites in: {spriteDir}");
        }

        // ?? Slice ?????????????????????????????????????????????????????????????

        static int ComputePPU(string dir, string idleName)
        {
            // Make texture readable temporarily to read dimensions
            string path     = $"{dir}/{idleName}.png";
            var    importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { Debug.LogWarning($"[BWN] ComputePPU: not found {path}"); return 462; }

            bool wasReadable = importer.isReadable;
            if (!wasReadable)
            {
                importer.textureType = TextureImporterType.Default;
                importer.isReadable  = true;
                importer.SaveAndReimport();
            }

            var tex    = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            int frameH = tex != null ? tex.height : 887;

            if (!wasReadable)
            {
                importer.isReadable = false;
                importer.SaveAndReimport();
            }

            int ppu = Mathf.RoundToInt(frameH / TargetWorldHeight);
            Debug.Log($"[BWN] PPU auto: {idleName} frame height={frameH}px ??PPU={ppu} ({frameH}/{TargetWorldHeight:F2}={frameH/TargetWorldHeight:F1})");
            return ppu;
        }

        static bool SliceSheet(string dir, string name, int ppu)
        {
            string path     = $"{dir}/{name}.png";
            var    importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { Debug.LogWarning($"[BWN] Not found: {path}"); return false; }

            // Pass 1 ??make readable for pixel inspection
            importer.textureType         = TextureImporterType.Default;
            importer.isReadable          = true;
            importer.alphaIsTransparency = true;
            importer.textureCompression  = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled       = false;
            importer.SaveAndReimport();

            var tex    = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            int texW   = tex.width;
            int texH   = tex.height;
            int frameW = texW / 4;
            var pixels = tex.GetPixels();

            var metas = new SpriteMetaData[4];
            for (int i = 0; i < 4; i++)
            {
                Vector2 pivot = DetectFootPivot(pixels, texW, i * frameW, frameW, texH);
                metas[i] = new SpriteMetaData
                {
                    name      = $"{name}_{i}",
                    rect      = new Rect(i * frameW, 0, frameW, texH),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot     = pivot,
                };
                Debug.Log($"[BWN] {name}_{i}: pivot ({pivot.x:F3}, {pivot.y:F3})");
            }

            importer.textureType         = TextureImporterType.Sprite;
            importer.spriteImportMode    = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = ppu;
            importer.isReadable          = false;
            importer.filterMode          = FilterMode.Bilinear;
            importer.maxTextureSize      = 2048;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled       = false;
            importer.textureCompression  = TextureImporterCompression.Uncompressed;
            importer.spritesheet         = metas;
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            Debug.Log($"[BWN] Sliced: {name} ({texW}횞{texH}, frame {frameW}횞{texH})");
            return true;
        }

        // Scans frame from bottom up; returns normalized pivot of the first row
        // with enough opaque pixels ??the foot baseline.
        static Vector2 DetectFootPivot(Color[] pixels, int texW,
                                        int frameX, int frameW, int frameH)
        {
            const float AlphaMin  = 0.15f;
            const int   MinOpaque = 4;

            for (int y = 0; y < frameH; y++)
            {
                int count = 0; float xSum = 0f;
                for (int x = 0; x < frameW; x++)
                {
                    int idx = y * texW + (frameX + x);
                    if (idx < pixels.Length && pixels[idx].a > AlphaMin)
                    { count++; xSum += x; }
                }
                if (count >= MinOpaque)
                    return new Vector2((xSum / count) / frameW, (float)y / frameH);
            }
            return new Vector2(0.5f, 0f);
        }

        // ?? Clips ?????????????????????????????????????????????????????????????

        static AnimationClip MakeClip(string dir, string animPrefix, string stateName,
                                       string sheetName, bool loop)
        {
            string path    = $"{dir}/{sheetName}.png";
            var    sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                                 .OfType<Sprite>().OrderBy(s => s.name).ToArray();

            if (sprites.Length == 0)
            {
                Debug.LogWarning($"[BWN] No sprites in {path} (state may be missing, skipping).");
                return null;
            }

            string clipName = $"{animPrefix}_{stateName}";
            var    clip     = new AnimationClip { name = clipName, frameRate = FrameRate };

            if (loop)
            {
                var settings = AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime = true;
                AnimationUtility.SetAnimationClipSettings(clip, settings);
            }

            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            var keys    = sprites.Select((s, i) =>
                new ObjectReferenceKeyframe { time = i / FrameRate, value = s }).ToArray();
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            string savePath = $"{dir}/{clipName}.anim";
            if (File.Exists(savePath)) AssetDatabase.DeleteAsset(savePath);
            AssetDatabase.CreateAsset(clip, savePath);
            return clip;
        }

        // ?? Animator ??????????????????????????????????????????????????????????

        static void BuildAnimatorController(string ctrlPath, string animPrefix,
            AnimationClip idle, AnimationClip walk,
            AnimationClip attack, AnimationClip hit, AnimationClip die,
            AnimationClip skill0, AnimationClip skill1, AnimationClip ultimate)
        {
            if (File.Exists(ctrlPath)) AssetDatabase.DeleteAsset(ctrlPath);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);

            ctrl.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Attack",   AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Skill0",   AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Skill1",   AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Ultimate", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Hit",      AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Die",      AnimatorControllerParameterType.Trigger);

            var sm = ctrl.layers[0].stateMachine;

            var stIdle   = sm.AddState("Idle");
            var stWalk   = sm.AddState("Walk");
            var stAttack = sm.AddState("Attack");
            var stHit    = sm.AddState("Hit");
            var stDie    = sm.AddState("Die");
            var stSkill0 = skill0   != null ? sm.AddState("Skill0")   : null;
            var stSkill1 = skill1   != null ? sm.AddState("Skill1")   : null;
            var stUlt    = ultimate != null ? sm.AddState("Ultimate") : null;

            stIdle.motion   = idle;
            stWalk.motion   = walk;
            stAttack.motion = attack;
            stHit.motion    = hit   != null ? hit   : idle;   // fallback if hit sheet missing
            stDie.motion    = die   != null ? die   : idle;
            if (stSkill0 != null) stSkill0.motion = skill0;
            if (stSkill1 != null) stSkill1.motion = skill1;
            if (stUlt    != null) stUlt.motion    = ultimate;

            sm.defaultState = stIdle;

            // Idle ??Walk
            BoolTransition(stIdle, stWalk, "IsMoving", true);
            BoolTransition(stWalk, stIdle, "IsMoving", false);

            // Any -> Attack / Skills / Hit / Die (triggers, instant, no self-transition)
            AnyTrigger(sm, stAttack, "Attack");
            if (stSkill0 != null) AnyTrigger(sm, stSkill0, "Skill0");
            if (stSkill1 != null) AnyTrigger(sm, stSkill1, "Skill1");
            if (stUlt    != null) AnyTrigger(sm, stUlt,    "Ultimate");
            AnyTrigger(sm, stHit,    "Hit");
            AnyTrigger(sm, stDie,    "Die");

            // Attack / Skills / Hit -> Idle (play full clip, then return)
            ExitToIdle(stAttack, stIdle);
            if (stSkill0 != null) ExitToIdle(stSkill0, stIdle);
            if (stSkill1 != null) ExitToIdle(stSkill1, stIdle);
            if (stUlt    != null) ExitToIdle(stUlt,    stIdle);
            ExitToIdle(stHit,    stIdle);
            // Die has no return ??object is destroyed externally
        }

        static void BoolTransition(AnimatorState from, AnimatorState to, string param, bool condTrue)
        {
            var t = from.AddTransition(to);
            t.AddCondition(condTrue ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, param);
            t.hasExitTime = false; t.duration = 0;
        }

        static void AnyTrigger(AnimatorStateMachine sm, AnimatorState target, string param)
        {
            var t = sm.AddAnyStateTransition(target);
            t.AddCondition(AnimatorConditionMode.If, 0, param);
            t.hasExitTime = false; t.duration = 0; t.canTransitionToSelf = false;
        }

        static void ExitToIdle(AnimatorState from, AnimatorState idle)
        {
            var t = from.AddTransition(idle);
            t.hasExitTime = true; t.exitTime = 1.0f; t.duration = 0;
        }

        // ?? Prefab wiring ??????????????????????????????????????????????????????

        // Assigns the first idle sprite and the animator controller to the agent prefab.
        // No-ops gracefully if the prefab hasn't been created yet (run Setup A-7 Map first).
        static void WirePrefab(Config cfg, string spriteDir, string ctrlPath)
        {
            if (!File.Exists(cfg.prefabPath))
            {
                Debug.LogWarning($"[BWN] Prefab not found: {cfg.prefabPath}. " +
                                 "Run 'BWN/Prototype/Setup A-7 Map' first, then re-run Setup Character.");
                return;
            }

            string idlePath  = $"{spriteDir}/{cfg.prefix}idle_4f.png";
            var firstSprite  = AssetDatabase.LoadAllAssetsAtPath(idlePath)
                                   .OfType<Sprite>().OrderBy(s => s.name).FirstOrDefault();
            var ctrl         = AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);

            var prefabRoot = PrefabUtility.LoadPrefabContents(cfg.prefabPath);

            // Real sprite uses PPU 462 ??scale (1,1,1) gives correct world height (887/462 = 1.92u)
            prefabRoot.transform.localScale = Vector3.one;

            var sr = prefabRoot.GetComponent<SpriteRenderer>();
            if (sr != null && firstSprite != null)
            {
                sr.sprite = firstSprite;
                sr.color  = Color.white;   // clear placeholder tint
            }

            var anim = prefabRoot.GetComponent<Animator>();
            if (anim == null) anim = prefabRoot.AddComponent<Animator>();
            if (ctrl != null) anim.runtimeAnimatorController = ctrl;

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, cfg.prefabPath);
            PrefabUtility.UnloadPrefabContents(prefabRoot);

            Debug.Log($"[BWN] {cfg.animPrefix} prefab wired: sprite={firstSprite?.name}, ctrl={ctrl?.name}");
        }
    }
}



