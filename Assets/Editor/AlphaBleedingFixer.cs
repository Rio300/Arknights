using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 캐릭터/적 PNG의 알파 블리딩 문제를 수정한다.
/// Menu: BWN > Fix Alpha Bleeding (Character PNGs)
///
/// 수행 작업:
///   - Assets/Art 하위의 모든 Transparent 폴더의 PNG 파일을 탐색
///   - TextureImporter.alphaIsTransparency = true 설정
///   - AssetDatabase.ImportAsset 으로 강제 재임포트
/// </summary>
public static class AlphaBleedingFixer
{
    [MenuItem("BWN/Fix Alpha Bleeding (Character PNGs)")]
    public static void FixAll()
    {
        string artRoot = "Assets/Art";
        string[] pngGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { artRoot });

        var fixed_   = new List<string>();
        var skipped  = new List<string>();

        foreach (string guid in pngGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);

            // Transparent 폴더의 PNG만 대상
            if (!assetPath.Contains("/Transparent/") || !assetPath.EndsWith(".png"))
            {
                skipped.Add(assetPath);
                continue;
            }

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) continue;

            if (!importer.alphaIsTransparency)
            {
                importer.alphaIsTransparency = true;
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                fixed_.Add(assetPath);
            }
        }

        if (fixed_.Count == 0)
        {
            Debug.Log("[AlphaBleedingFixer] 모든 대상 PNG가 이미 alphaIsTransparency=true 입니다.");
        }
        else
        {
            Debug.Log($"[AlphaBleedingFixer] {fixed_.Count}개 파일 수정 완료:\n"
                      + string.Join("\n", fixed_));
        }
    }

    /// <summary>
    /// 현재 Project 창에서 선택된 Texture2D에만 적용한다.
    /// </summary>
    [MenuItem("BWN/Fix Alpha Bleeding (Selected PNGs)")]
    public static void FixSelected()
    {
        var fixed_ = new List<string>();

        foreach (Object obj in Selection.objects)
        {
            string assetPath = AssetDatabase.GetAssetPath(obj);
            if (!assetPath.EndsWith(".png")) continue;

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) continue;

            importer.alphaIsTransparency = true;
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            fixed_.Add(assetPath);
        }

        Debug.Log($"[AlphaBleedingFixer] 선택 파일 {fixed_.Count}개 수정:\n"
                  + string.Join("\n", fixed_));
    }
}
