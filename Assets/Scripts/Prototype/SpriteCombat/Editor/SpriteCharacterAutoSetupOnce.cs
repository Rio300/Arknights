using System.IO;
using UnityEditor;
using UnityEngine;

namespace Prototype.SpriteCombat.Editor
{
    [InitializeOnLoad]
    static class SpriteCharacterAutoSetupOnce
    {
        const string MarkerPath = "Assets/Scripts/Prototype/SpriteCombat/Editor/.seoha_setup_once";

        static SpriteCharacterAutoSetupOnce()
        {
            EditorApplication.delayCall += RunIfMarked;
        }

        static void RunIfMarked()
        {
            if (!File.Exists(MarkerPath)) return;

            File.Delete(MarkerPath);
            AssetDatabase.Refresh();
            SpriteCharacterSetup.SetupSeoha();
            Debug.Log("[BWN] One-shot Seoha sprite setup completed.");
        }
    }
}
