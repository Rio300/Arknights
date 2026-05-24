using UnityEditor;
using UnityEngine;

namespace BWN.Editor
{
    public static class ProjectReorganizer
    {
        [MenuItem("BWN/Project/Reorganize Folders")]
        static void Reorganize()
        {
            if (!EditorUtility.DisplayDialog(
                "폴더 재구성",
                "다음 폴더를 Assets/Engine/ 하위로 이동합니다:\n\n" +
                "  Audio  /  Fonts  /  Prefabs\n" +
                "  Scenes  /  Scripts  /  Settings\n\n" +
                "아래 폴더는 현행 유지:\n" +
                "  Art  /  BWN_Docs  /  Data  /  TextMesh Pro\n\n" +
                "계속하시겠습니까?",
                "이동", "취소"))
                return;

            if (!AssetDatabase.IsValidFolder("Assets/Engine"))
                AssetDatabase.CreateFolder("Assets", "Engine");

            string[] toMove = { "Audio", "Fonts", "Prefabs", "Scenes", "Scripts", "Settings" };

            foreach (var folder in toMove)
            {
                string src = $"Assets/{folder}";
                string dst = $"Assets/Engine/{folder}";

                if (!AssetDatabase.IsValidFolder(src))
                {
                    Debug.Log($"[BWN] {src} 없음 — 건너뜀");
                    continue;
                }
                if (AssetDatabase.IsValidFolder(dst))
                {
                    Debug.LogWarning($"[BWN] {dst} 이미 존재 — 건너뜀");
                    continue;
                }

                string err = AssetDatabase.MoveAsset(src, dst);
                if (!string.IsNullOrEmpty(err))
                    Debug.LogError($"[BWN] 이동 실패 {src} → {dst}: {err}");
                else
                    Debug.Log($"[BWN] ✓ {src} → {dst}");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                "[BWN] 폴더 재구성 완료.\n\n" +
                "바로 보이는 것: Art/ | BWN_Docs/ | Data/\n" +
                "묶음 처리됨: Engine/ (Audio, Fonts, Prefabs, Scenes, Scripts, Settings)\n" +
                "건드리지 않음: TextMesh Pro/\n\n" +
                "씬·스크립트 레퍼런스는 GUID 기반으로 자동 유지됩니다."
            );
        }

        [MenuItem("BWN/Project/Reorganize Folders", validate = true)]
        static bool ReorganizeValidate()
        {
            // Engine 폴더 안에 Scripts가 이미 있으면 메뉴 비활성화
            return !AssetDatabase.IsValidFolder("Assets/Engine/Scripts");
        }
    }
}
