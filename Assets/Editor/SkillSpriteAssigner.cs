using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 서하·이린·소아 스킬 스프라이트를 해당 SkillData asset의 effectSprite에 자동 할당한다.
/// Menu: BWN > Assign Skill Sprites (서하·이린·소아)
///
/// 전제: 스프라이트 PNG가 이미 임포트된 상태여야 한다.
/// Unity Editor가 열리면 자동 임포트되므로, 이 메뉴를 한 번 실행하면 된다.
/// </summary>
public static class SkillSpriteAssigner
{
    // ── 스프라이트 경로 → 스킬 인덱스 매핑 ───────────────────────
    private static readonly (string spritePath, int skillIndex)[] _map = new[]
    {
        // 서하 (Transparent 버전 우선)
        ("Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_s1_precision_snipe_4f.png",  1),
        ("Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_s2_linear_pierce_4f.png",   16),
        ("Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_ult_white_night_aimline_4f.png", 17),

        // 이린
        ("Assets/Art/Characters/Irin/Irin_skill_s1_4f.png",  3),
        ("Assets/Art/Characters/Irin/Irin_skill_s2_4f.png", 18),
        ("Assets/Art/Characters/Irin/Irin_skill_s3_4f.png", 19),

        // 소아
        ("Assets/Art/Characters/Soa/soa_skill_s1_4f.png", 20),
        ("Assets/Art/Characters/Soa/soa_skill_s2_4f.png", 21),
        ("Assets/Art/Characters/Soa/soa_skill_s3_4f.png", 22),
    };

    [MenuItem("BWN/Assign Skill Sprites (서하·이린·소아)")]
    public static void AssignAll()
    {
        // 스킬 데이터 전체 로드
        string[] skillGuids = AssetDatabase.FindAssets("t:SkillData", new[] { "Assets/Data/Skills" });
        var skillMap = new Dictionary<int, SkillData>();
        foreach (string guid in skillGuids)
        {
            string path  = AssetDatabase.GUIDToAssetPath(guid);
            var    skill = AssetDatabase.LoadAssetAtPath<SkillData>(path);
            if (skill != null)
                skillMap[skill.index] = skill;
        }

        int assigned = 0;
        int missing  = 0;

        foreach (var (spritePath, skillIndex) in _map)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite == null)
            {
                Debug.LogWarning($"[SkillSpriteAssigner] 스프라이트 없음: {spritePath}");
                missing++;
                continue;
            }

            if (!skillMap.TryGetValue(skillIndex, out var skill))
            {
                Debug.LogWarning($"[SkillSpriteAssigner] SkillData index={skillIndex} 없음");
                missing++;
                continue;
            }

            if (skill.effectSprite == sprite) continue; // 이미 동일하면 스킵

            skill.effectSprite = sprite;
            EditorUtility.SetDirty(skill);
            Debug.Log($"[SkillSpriteAssigner] [{skillIndex}] {skill.skillName} ← {spritePath}");
            assigned++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[SkillSpriteAssigner] 완료: {assigned}개 할당, {missing}개 누락");
        EditorUtility.DisplayDialog(
            "Skill Sprite Assigner",
            $"완료\n  할당: {assigned}개\n  누락: {missing}개\n\n누락 항목은 Console을 확인하세요.",
            "OK");
    }
}
