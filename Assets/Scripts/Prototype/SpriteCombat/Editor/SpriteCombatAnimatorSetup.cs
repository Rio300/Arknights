using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Menu: BWN ▶ Prototype ▶ Setup Seoha Sprites & Animator
// Run once after placing sprite sheets in the SpritePrototype folder.
// Creates: sliced sprites, 4 animation clips, SeohaAnimator.controller
namespace Prototype.SpriteCombat.Editor
{
    public static class SpriteCombatAnimatorSetup
    {
        const string SpritePath = "Assets/Art/Characters/Seoha/SpritePrototype";
        const float  FrameRate  = 8f;
        const int    FrameW     = 443;   // 1774 / 4
        const int    FrameH     = 887;
        // 887px source frame → 1.92 world units = 192px @ 100 PPU equivalent
        const int    PPU        = 462;

        [MenuItem("BWN/Prototype/Setup Seoha Sprites & Animator")]
        static void Setup()
        {
            // ── 1. Slice each sheet into 4 frames ────────────────────────
            SliceSheet("seoha_idle_4f");
            SliceSheet("seoha_walk_4f");
            SliceSheet("seoha_attack_4f");
            SliceSheet("seoha_die_4f");

            // ── 2. Build animation clips ──────────────────────────────────
            var idle   = MakeClip("Seoha_Idle",   "seoha_idle_4f",   loop: true);
            var walk   = MakeClip("Seoha_Walk",   "seoha_walk_4f",   loop: true);
            var attack = MakeClip("Seoha_Attack", "seoha_attack_4f", loop: false);
            var die    = MakeClip("Seoha_Die",    "seoha_die_4f",    loop: false);

            if (idle == null || attack == null)
            {
                Debug.LogError("[BWN] Clip creation failed — check console above.");
                return;
            }

            // ── 3. Build AnimatorController ───────────────────────────────
            string ctrlPath = $"{SpritePath}/SeohaAnimator.controller";
            if (File.Exists(ctrlPath)) AssetDatabase.DeleteAsset(ctrlPath);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);

            ctrl.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Attack",   AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Die",      AnimatorControllerParameterType.Trigger);

            var sm = ctrl.layers[0].stateMachine;

            var stIdle   = sm.AddState("Idle");
            var stWalk   = sm.AddState("Walk");
            var stAttack = sm.AddState("Attack");
            var stDie    = sm.AddState("Die");

            stIdle.motion   = idle;
            stWalk.motion   = walk;
            stAttack.motion = attack;
            stDie.motion    = die;

            sm.defaultState = stIdle;

            // Idle ↔ Walk
            Transition(stIdle, stWalk, "IsMoving", condTrue: true);
            Transition(stWalk, stIdle, "IsMoving", condTrue: false);

            // Any → Attack (trigger, no exit time, can't self-transition)
            var tAtk = sm.AddAnyStateTransition(stAttack);
            tAtk.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            tAtk.hasExitTime = false; tAtk.duration = 0; tAtk.canTransitionToSelf = false;

            // Attack → Idle (play full clip, then return)
            var tBack = stAttack.AddTransition(stIdle);
            tBack.hasExitTime = true; tBack.exitTime = 1.0f; tBack.duration = 0;

            // Any → Die
            var tDie = sm.AddAnyStateTransition(stDie);
            tDie.AddCondition(AnimatorConditionMode.If, 0, "Die");
            tDie.hasExitTime = false; tDie.duration = 0; tDie.canTransitionToSelf = false;

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[BWN] Seoha setup complete!\n" +
                      "Next:\n" +
                      "  1. Select 'Seoha' in the Hierarchy\n" +
                      "  2. Add Component → Animator\n" +
                      $"  3. Drag '{ctrlPath}' onto the Controller field");
        }

        // ── Helpers ──────────────────────────────────────────────────────

        static void SliceSheet(string name)
        {
            string path     = $"{SpritePath}/{name}.png";
            var    importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { Debug.LogError($"[BWN] Not found: {path}"); return; }

            // Pass 1 — make readable so we can inspect pixel data.
            importer.textureType         = TextureImporterType.Default;
            importer.isReadable          = true;
            importer.alphaIsTransparency = true;
            importer.textureCompression  = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled       = false;
            importer.SaveAndReimport();

            var tex    = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var pixels = tex.GetPixels();   // (0,0) = bottom-left in Unity
            int texW   = tex.width;

            // Pass 2 — apply Multiple mode with per-frame foot-detected pivots.
            var metas = new SpriteMetaData[4];
            for (int i = 0; i < 4; i++)
            {
                Vector2 pivot = DetectFootPivot(pixels, texW, i * FrameW, FrameW, FrameH);
                metas[i] = new SpriteMetaData
                {
                    name      = $"{name}_{i}",
                    rect      = new Rect(i * FrameW, 0, FrameW, FrameH),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot     = pivot
                };
                Debug.Log($"[BWN] {name}_{i}: foot pivot = ({pivot.x:F3}, {pivot.y:F3})");
            }

            importer.textureType         = TextureImporterType.Sprite;
            importer.spriteImportMode    = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = PPU;
            importer.isReadable          = false;
            importer.filterMode          = FilterMode.Bilinear;
            importer.maxTextureSize      = 2048;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled       = false;
            importer.textureCompression  = TextureImporterCompression.Uncompressed;
            importer.spritesheet         = metas;

            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            Debug.Log($"[BWN] Sliced: {name} with auto foot pivots.");
        }

        // Scan frame from bottom row upward.
        // Returns the normalized pivot of the lowest row that has enough opaque pixels
        // — this corresponds to where the character's feet touch the ground.
        static Vector2 DetectFootPivot(Color[] pixels, int texW,
                                        int frameX, int frameW, int frameH)
        {
            const float AlphaMin    = 0.15f;
            const int   MinOpaque   = 4;     // at least 4 solid pixels = real foot row

            for (int y = 0; y < frameH; y++)   // y=0 is the bottom of the image
            {
                int   count = 0;
                float xSum  = 0f;

                for (int x = 0; x < frameW; x++)
                {
                    int idx = y * texW + (frameX + x);
                    if (idx < pixels.Length && pixels[idx].a > AlphaMin)
                    {
                        count++;
                        xSum += x;
                    }
                }

                if (count >= MinOpaque)
                {
                    float pivotX = (xSum / count) / frameW;   // horizontal centroid, normalized
                    float pivotY = (float)y / frameH;          // distance from frame bottom
                    return new Vector2(pivotX, pivotY);
                }
            }

            return new Vector2(0.5f, 0f);   // fallback: bottom-center
        }

        static AnimationClip MakeClip(string clipName, string sheetName, bool loop)
        {
            string path    = $"{SpritePath}/{sheetName}.png";
            var    sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                                 .OfType<Sprite>()
                                 .OrderBy(s => s.name)
                                 .ToArray();

            if (sprites.Length == 0)
            {
                Debug.LogError($"[BWN] No sprites in {path} — slice step may have failed.");
                return null;
            }

            var clip = new AnimationClip { name = clipName, frameRate = FrameRate };

            if (loop)
            {
                var cfg = AnimationUtility.GetAnimationClipSettings(clip);
                cfg.loopTime = true;
                AnimationUtility.SetAnimationClipSettings(clip, cfg);
            }

            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            var keys    = sprites.Select((s, i) =>
                new ObjectReferenceKeyframe { time = i / FrameRate, value = s }).ToArray();
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            string savePath = $"{SpritePath}/{clipName}.anim";
            if (File.Exists(savePath)) AssetDatabase.DeleteAsset(savePath);
            AssetDatabase.CreateAsset(clip, savePath);
            return clip;
        }

        static void Transition(AnimatorState from, AnimatorState to, string param, bool condTrue)
        {
            var t = from.AddTransition(to);
            t.AddCondition(condTrue ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, param);
            t.hasExitTime = false;
            t.duration    = 0;
        }
    }
}
