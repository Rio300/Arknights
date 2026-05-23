using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Prototype.SpriteCombat.Editor
{
    public class SpriteClipRebuildWindow : EditorWindow
    {
        static readonly string[] CharNames  = { "Seoha", "Irin", "Soa", "ChairFigure" };
        static readonly string[] StateNames = { "Idle", "Walk", "Attack", "Hit", "Die" };
        static readonly string[] SrcDirs    =
        {
            "Assets/Art/Characters/Seoha/SpritePrototype",
            "Assets/Art/Characters/Irin",
            "Assets/Art/Characters/Soa",
            "Assets/Art/Enemies/ChairFigure/SpritePrototype",
        };
        static readonly string[] Prefixes  = { "seoha_", "Irin_", "soa_", "chair-figure_" };
        static readonly string[] StateKeys = { "idle_4f", "walk_4f", "attack_4f", "hit_4f", "die_4f" };

        int   _charIdx  = 0;
        int   _stateIdx = 0;
        float _fps      = 6f;

        [MenuItem("BWN/Prototype/Rebuild Clip")]
        static void Open() => GetWindow<SpriteClipRebuildWindow>("Rebuild Clip");

        void OnGUI()
        {
            EditorGUILayout.Space(8f);
            _charIdx  = EditorGUILayout.Popup("Character", _charIdx,  CharNames);
            _stateIdx = EditorGUILayout.Popup("State",     _stateIdx, StateNames);
            _fps      = EditorGUILayout.FloatField("FPS",  _fps);
            if (_fps < 1f)  _fps = 1f;
            if (_fps > 60f) _fps = 60f;

            EditorGUILayout.Space(6f);

            string transparent = SrcDirs[_charIdx] + "/Transparent";
            string spriteDir   = AssetDatabase.IsValidFolder(transparent) ? transparent : SrcDirs[_charIdx];
            string sheetFile   = Prefixes[_charIdx] + StateKeys[_stateIdx];
            string sheetPath   = spriteDir + "/" + sheetFile + ".png";
            string clipName    = CharNames[_charIdx] + "_" + StateNames[_stateIdx];
            string clipPath    = spriteDir + "/" + clipName + ".anim";

            bool found = File.Exists(sheetPath);
            EditorGUILayout.HelpBox(
                found ? "Sheet: " + sheetPath + "\nClip:  " + clipPath
                      : "Sheet not found:\n" + sheetPath,
                found ? MessageType.Info : MessageType.Warning);

            EditorGUILayout.Space(4f);
            GUI.enabled = found;
            if (GUILayout.Button("Rebuild  " + clipName + "  @ " + _fps + " fps", GUILayout.Height(36)))
                Rebuild(spriteDir, CharNames[_charIdx], StateNames[_stateIdx], sheetFile, _fps);
            GUI.enabled = true;
        }

        static void Rebuild(string spriteDir, string charName, string stateName,
                             string sheetName, float fps)
        {
            string path    = spriteDir + "/" + sheetName + ".png";
            var    sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                                 .OfType<Sprite>().OrderBy(s => s.name).ToArray();

            if (sprites.Length == 0)
            {
                Debug.LogError("[BWN] No sprites in " + path + ". Run Setup Character first.");
                return;
            }

            bool   loop     = stateName == "Idle" || stateName == "Walk";
            string clipName = charName + "_" + stateName;
            var    clip     = new AnimationClip { name = clipName, frameRate = fps };

            if (loop)
            {
                var settings = AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime = true;
                AnimationUtility.SetAnimationClipSettings(clip, settings);
            }

            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            var keys    = sprites.Select((s, i) =>
                new ObjectReferenceKeyframe { time = i / fps, value = s }).ToArray();
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            string savePath = spriteDir + "/" + clipName + ".anim";
            if (File.Exists(savePath)) AssetDatabase.DeleteAsset(savePath);
            AssetDatabase.CreateAsset(clip, savePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[BWN] Rebuilt: " + clipName + " @ " + fps + "fps  (" + sprites.Length + " frames)");
        }
    }
}
