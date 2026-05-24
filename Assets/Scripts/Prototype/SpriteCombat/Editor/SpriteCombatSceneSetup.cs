using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor-only — lives in an Editor folder, never included in builds.
namespace Prototype.SpriteCombat.Editor
{
    /// <summary>
    /// Menu: BWN ▶ Prototype ▶ Setup A-7 Map
    ///
    /// 씬 레이아웃(웨이포인트·슬롯 위치)은 씬에서 직접 편집.
    /// 웨이브·캐릭터·적 수치는 Assets/Data/Prototype/SpriteCombat/ 데이터 에셋에서 편집.
    ///
    /// Map layout (orthographic size 5.5, camera at y=-0.7):
    ///
    ///   Upper corridor  [Slot C]  [Slot D]
    ///   ←←←←←←←←←←←←←←←←←←←←←←← Goal
    ///             ↑
    ///             ↑ (vertical bend)
    ///   [Slot A]  [Slot B]
    ///   Spawn →→→→→→→→→→→→→→ bend →→
    ///
    /// </summary>
    public static class SpriteCombatSceneSetup
    {
        const string ScenePath       = "Assets/Scenes/SpriteCombatPrototype.unity";
        const string PrefabDir       = "Assets/Prefabs/Prototype";
        const string DataDir         = "Assets/Data/Prototype/SpriteCombat";
        const string EnemyPrefabPath = "Assets/Prefabs/Prototype/EnemyDummy.prefab";
        const string SeohaPrefabPath = "Assets/Prefabs/Prototype/SeohaDummy.prefab";
        const string IrinPrefabPath  = "Assets/Prefabs/Prototype/IrinDummy.prefab";
        const string SoaPrefabPath   = "Assets/Prefabs/Prototype/SoaDummy.prefab";
        const string BgPath          = "Assets/Art/Backgrounds/Chapter01/chapter01_small_school_defense_bg.png";
        const string WaveCsvPath     = "Assets/Data/Prototype/SpriteCombat/WaveTable_A7.csv";

        const float CamOrthoSize = 5.5f;
        const float CamAspect    = 16f / 9f;
        static readonly Vector3 CamCenter = new Vector3(0f, -0.7f, 0f);

        // ── Sprite scale calibration ────────────────────────────────────────
        // 각 캐릭터/적 프리팹의 localScale을 실제 스프라이트 PPU 기준으로 재보정한다.
        // 규격: 전 유닛 1.92 world units (카메라 11wu 높이의 17.4%)
        // 각 스프라이트 PPU가 해당 높이로 캘리브레이션되어 있으므로 scale 1.0 = 1.92wu
        // 서하  : frame 443×887px / PPU 462 → 887/462 = 1.919wu
        // 이린  : frame 512×1024px / PPU 533 → 1024/533 = 1.921wu
        // 소아  : frame 384×1024px / PPU 533 → 1024/533 = 1.921wu
        // 의자인형 : frame 512×1024px / PPU 533 → 1024/533 = 1.921wu
        static readonly (string path, float scale)[] PrefabScaleTable =
        {
            (SeohaPrefabPath, 1.0f),
            (IrinPrefabPath,  1.0f),
            (SoaPrefabPath,   1.0f),
            (EnemyPrefabPath, 1.0f),
        };

        // ── Animator controller paths ───────────────────────────────────────
        const string IrinCtrlPath   = "Assets/Art/Characters/Irin/Transparent/IrinAnimator.controller";
        const string SeohaCtrlPath  = "Assets/Art/Characters/Seoha/SpritePrototype/Transparent/SeohaAnimator.controller";
        const string SoaCtrlPath    = "Assets/Art/Characters/Soa/Transparent/SoaAnimator.controller";
        const string EnemyCtrlPath  = "Assets/Art/Enemies/ChairFigure/SpritePrototype/Transparent/ChairFigureAnimator.controller";

        const string IrinSpritePath  = "Assets/Art/Characters/Irin/Transparent/Irin_idle_4f.png";
        const string SeohaSpritePath = "Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_idle_4f.png";
        const string SoaSpritePath   = "Assets/Art/Characters/Soa/Transparent/soa_idle_4f.png";
        const string EnemySpritePath = "Assets/Art/Enemies/ChairFigure/SpritePrototype/Transparent/chair-figure_idle_4f.png";

        [MenuItem("BWN/Prototype/Fix Animator Controllers")]
        static void FixAnimatorControllers()
        {
            var table = new (string prefab, string ctrl, string sprite)[]
            {
                (IrinPrefabPath,  IrinCtrlPath,  IrinSpritePath),
                (SeohaPrefabPath, SeohaCtrlPath, SeohaSpritePath),
                (SoaPrefabPath,   SoaCtrlPath,   SoaSpritePath),
                (EnemyPrefabPath, EnemyCtrlPath, EnemySpritePath),
            };

            int fixed_ = 0;
            foreach (var (prefabPath, ctrlPath, spritePath) in table)
            {
                var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ctrlPath);
                if (ctrl == null)
                {
                    Debug.LogError($"[BWN] Controller 없음: {ctrlPath}");
                    continue;
                }

                var contents = PrefabUtility.LoadPrefabContents(prefabPath);
                if (contents == null)
                {
                    Debug.LogError($"[BWN] Prefab 없음: {prefabPath}");
                    continue;
                }

                var anim = contents.GetComponent<Animator>();
                if (anim == null) anim = contents.AddComponent<Animator>();
                anim.runtimeAnimatorController = ctrl;

                // 초기 스프라이트가 null이면 idle 프레임으로 복구
                var sr = contents.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite == null)
                {
                    var sprites = AssetDatabase.LoadAllAssetsAtPath(spritePath);
                    foreach (var asset in sprites)
                    {
                        if (asset is Sprite s) { sr.sprite = s; break; }
                    }
                }

                PrefabUtility.SaveAsPrefabAsset(contents, prefabPath);
                PrefabUtility.UnloadPrefabContents(contents);
                fixed_++;
                Debug.Log($"[BWN] {System.IO.Path.GetFileNameWithoutExtension(prefabPath)} → {System.IO.Path.GetFileNameWithoutExtension(ctrlPath)}");
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[BWN] Fix Animator Controllers 완료 — {fixed_}개 프리팹 갱신");
        }

        [MenuItem("BWN/Prototype/Fix Sprite Scales")]
        static void FixSpriteScales()
        {
            int fixed_ = 0;
            foreach (var (path, scale) in PrefabScaleTable)
            {
                var contents = PrefabUtility.LoadPrefabContents(path);
                if (contents == null)
                {
                    Debug.LogWarning($"[BWN] Fix Scales: 프리팹 없음 — {path}");
                    continue;
                }
                contents.transform.localScale = new Vector3(scale, scale, 0.5f);
                PrefabUtility.SaveAsPrefabAsset(contents, path);
                PrefabUtility.UnloadPrefabContents(contents);
                fixed_++;
                Debug.Log($"[BWN] {System.IO.Path.GetFileNameWithoutExtension(path)} → scale {scale:F3}");
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[BWN] Fix Sprite Scales 완료 — {fixed_}개 프리팹 갱신");
        }

        // ── Background helpers ──────────────────────────────────────────────

        [MenuItem("BWN/Prototype/Apply Background")]
        static void ApplyBackgroundMenu()
        {
            var bgGo = GameObject.Find("Background");
            if (bgGo == null)
            {
                Debug.LogError("[BWN] 'Background' 오브젝트가 씬에 없습니다. Setup A-7 Map을 먼저 실행하세요.");
                return;
            }
            if (ApplyBgSprite(bgGo))
            {
                EditorSceneManager.MarkSceneDirty(bgGo.scene);
                EditorSceneManager.SaveOpenScenes();
            }
        }

        static bool ApplyBgSprite(GameObject bgGo)
        {
            var importer = AssetImporter.GetAtPath(BgPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError("[BWN] Background PNG 없음: " + BgPath);
                return false;
            }

            importer.textureType        = TextureImporterType.Sprite;
            importer.spriteImportMode   = SpriteImportMode.Single;
            importer.mipmapEnabled      = false;
            importer.filterMode         = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BgPath);
            if (bgSprite == null)
            {
                Debug.LogError("[BWN] Sprite 로드 실패: " + BgPath);
                return false;
            }

            var sr = bgGo.GetComponent<SpriteRenderer>();
            if (sr == null) sr = bgGo.AddComponent<SpriteRenderer>();
            sr.sprite       = bgSprite;
            sr.color        = Color.white;
            sr.sortingOrder = -10;

            float camH  = CamOrthoSize * 2f;
            float camW  = camH * CamAspect;
            float sprW  = bgSprite.rect.width  / bgSprite.pixelsPerUnit;
            float sprH  = bgSprite.rect.height / bgSprite.pixelsPerUnit;
            float scale = Mathf.Max(camW / sprW, camH / sprH);
            bgGo.transform.localScale = new Vector3(scale, scale, 1f);
            bgGo.transform.position   = CamCenter;

            Debug.Log($"[BWN] Background 적용 완료\n  {bgSprite.rect.width}×{bgSprite.rect.height}px" +
                      $"  →  {sprW * scale:F2}×{sprH * scale:F2} wu  (scale {scale:F4})");
            return true;
        }

        // ── A-7 map constants ───────────────────────────────────────────────

        static readonly Vector3[] WaypointPositions =
        {
            new Vector3( 8.5f, -2.2f, 0f),
            new Vector3( 0f,   -2.2f, 0f),
            new Vector3( 0f,    0.8f, 0f),
            new Vector3(-8.5f,  0.8f, 0f),
        };
        static readonly string[] WaypointNames = { "WP_Spawn", "WP_BendBottom", "WP_BendTop", "WP_Goal" };

        static readonly Vector3[] SlotPositions =
        {
            new Vector3( 5.5f, -0.9f, 0f),
            new Vector3( 2.0f, -0.9f, 0f),
            new Vector3(-2.5f,  2.1f, 0f),
            new Vector3(-6.0f,  2.1f, 0f),
        };
        static readonly string[] SlotNames = { "Slot_A", "Slot_B", "Slot_C", "Slot_D" };

        // ── Menu entries ────────────────────────────────────────────────────

        [MenuItem("BWN/Prototype/Setup A-7 Map")]
        static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sq  = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            float swu = sq.rect.height / sq.pixelsPerUnit;
            Vector3 WS(float wu) => new Vector3(wu / swu, wu / swu, 1f);
            Vector3 WS2(float wuX, float wuY) => new Vector3(wuX / swu, wuY / swu, 1f);

            // ── Camera ────────────────────────────────────────────────────
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam   = camGo.AddComponent<Camera>();
            cam.orthographic      = true;
            cam.orthographicSize  = CamOrthoSize;
            cam.transform.position = new Vector3(0f, -0.7f, -10f);
            cam.clearFlags        = CameraClearFlags.SolidColor;
            cam.backgroundColor   = new Color(0.08f, 0.09f, 0.13f);
            camGo.AddComponent<AudioListener>();

            // ── Background ───────────────────────────────────────────────
            var bgGo = MakeSprite("Background", sq, new Color(0.10f, 0.11f, 0.16f), -10,
                CamCenter, WS2(25f, 14f));
            ApplyBgSprite(bgGo);

            // ── Floor strips ─────────────────────────────────────────────
            MakeSprite("Floor_Lower",     sq, new Color(0.22f, 0.26f, 0.32f), -5,
                new Vector3( 4.25f, -2.6f, 0f), WS2(9f, 0.7f));
            MakeSprite("Floor_Connector", sq, new Color(0.20f, 0.24f, 0.30f), -5,
                new Vector3( 0f,   -0.7f, 0f), WS2(1.2f, 3.4f));
            MakeSprite("Floor_Upper",     sq, new Color(0.22f, 0.26f, 0.32f), -5,
                new Vector3(-4.25f,  0.4f, 0f), WS2(9f, 0.7f));

            // ── Goal & Spawn markers ──────────────────────────────────────
            MakeSprite("Marker_Goal",  sq, new Color(0.75f, 0.18f, 0.18f), -4,
                new Vector3(-8.5f, 0.8f,  0f), WS2(0.8f, 1.5f));
            MakeSprite("Marker_Spawn", sq, new Color(0.25f, 0.35f, 0.25f), -4,
                new Vector3( 8.5f, -2.2f, 0f), WS2(0.8f, 1.5f));

            // ── Waypoint path ─────────────────────────────────────────────
            var pathGo = new GameObject("EnemyWaypointPath");
            var wpPath = pathGo.AddComponent<WaypointPath>();

            var wpTransforms = new Transform[WaypointPositions.Length];
            for (int i = 0; i < WaypointPositions.Length; i++)
            {
                var wp = new GameObject(WaypointNames[i]);
                wp.transform.SetParent(pathGo.transform, worldPositionStays: false);
                wp.transform.position = WaypointPositions[i];
                wpTransforms[i] = wp.transform;
            }
            var pathSO     = new SerializedObject(wpPath);
            var wpListProp = pathSO.FindProperty("waypoints");
            wpListProp.arraySize = wpTransforms.Length;
            for (int i = 0; i < wpTransforms.Length; i++)
                wpListProp.GetArrayElementAtIndex(i).objectReferenceValue = wpTransforms[i];
            pathSO.ApplyModifiedPropertiesWithoutUndo();

            // ── Deployment slots ──────────────────────────────────────────
            var slotsParent    = new GameObject("DeploymentSlots");
            var slotComponents = new DeploymentSlot[SlotPositions.Length];
            EnsureFolder(PrefabDir);

            for (int i = 0; i < SlotPositions.Length; i++)
            {
                var slotGo = new GameObject(SlotNames[i]);
                slotGo.transform.SetParent(slotsParent.transform, worldPositionStays: false);
                slotGo.transform.position = SlotPositions[i];

                var sr = slotGo.AddComponent<SpriteRenderer>();
                sr.sprite       = sq;
                sr.color        = new Color(1f, 0.85f, 0f, 0.55f);
                sr.sortingOrder = -1;
                slotGo.transform.localScale = WS(0.9f);

                var col  = slotGo.AddComponent<BoxCollider2D>();
                col.size = new Vector2(swu, swu);

                slotComponents[i] = slotGo.AddComponent<DeploymentSlot>();
            }

            // ── Prefabs ───────────────────────────────────────────────────
            AssetDatabase.Refresh();

            var enemyPrefab = SaveAgentPrefab("EnemyDummy",  EnemyPrefabPath, sq, swu,
                new Color(1.00f, 0.33f, 0.33f), enemy: true);
            var seohaPrefab = SaveAgentPrefab("SeohaDummy",  SeohaPrefabPath, sq, swu,
                new Color(0.40f, 0.75f, 1.00f));
            var irinPrefab  = SaveAgentPrefab("IrinDummy",   IrinPrefabPath,  sq, swu,
                new Color(1.00f, 0.60f, 0.80f));
            var soaPrefab   = SaveAgentPrefab("SoaDummy",    SoaPrefabPath,   sq, swu,
                new Color(0.80f, 0.60f, 1.00f));

            // ── Data assets ───────────────────────────────────────────────
            EnsureFolder(DataDir);

            var chairData = GetOrCreate<EnemyData>("Assets/Data/Prototype/SpriteCombat/ChairFigure.asset");
            chairData.id             = "ChairFigure";
            chairData.maxHp          = 100f;
            chairData.moveSpeed      = 1.2f;
            chairData.blockRadius    = 1.8f;
            chairData.attackDamage   = 10f;
            chairData.attackCooldown = 1.5f;
            chairData.prefab         = enemyPrefab;
            EditorUtility.SetDirty(chairData);

            var seohaData = GetOrCreate<AgentData>("Assets/Data/Prototype/SpriteCombat/Seoha.asset");
            seohaData.id                      = "Seoha";
            seohaData.displayName             = "서하";
            seohaData.slotType                = SlotType.Ranged;
            seohaData.cardColor               = new Color(0.88f, 0.55f, 0.65f, 1f);
            seohaData.maxHp                   = 200f;
            seohaData.searchRange             = 4f;
            seohaData.attackDamage            = 25f;
            seohaData.attackCooldown          = 1.2f;
            seohaData.attackHitDelay          = 0.35f;
            seohaData.spriteDefaultFacingRight = false;
            seohaData.prefab                  = seohaPrefab;
            EditorUtility.SetDirty(seohaData);

            var irinData = GetOrCreate<AgentData>("Assets/Data/Prototype/SpriteCombat/Irin.asset");
            irinData.id                      = "Irin";
            irinData.displayName             = "이린";
            irinData.slotType                = SlotType.Hybrid;
            irinData.cardColor               = new Color(0.50f, 0.68f, 0.92f, 1f);
            irinData.maxHp                   = 120f;
            irinData.searchRange             = 6f;
            irinData.attackDamage            = 30f;
            irinData.attackCooldown          = 1.5f;
            irinData.attackHitDelay          = 0.3f;
            irinData.spriteDefaultFacingRight = false;
            irinData.prefab                  = irinPrefab;
            EditorUtility.SetDirty(irinData);

            var soaData = GetOrCreate<AgentData>("Assets/Data/Prototype/SpriteCombat/Soa.asset");
            soaData.id                      = "Soa";
            soaData.displayName             = "소아";
            soaData.slotType                = SlotType.Melee;
            soaData.cardColor               = new Color(0.50f, 0.85f, 0.60f, 1f);
            soaData.maxHp                   = 100f;
            soaData.searchRange             = 7f;
            soaData.attackDamage            = 20f;
            soaData.attackCooldown          = 1.0f;
            soaData.attackHitDelay          = 0.25f;
            soaData.spriteDefaultFacingRight = false;
            soaData.prefab                  = soaPrefab;
            EditorUtility.SetDirty(soaData);

            // ── Wave CSV (없으면 생성, 있으면 유지) ───────────────────────────
            if (!System.IO.File.Exists(System.IO.Path.Combine(
                    Application.dataPath, "Data/Prototype/SpriteCombat/WaveTable_A7.csv")))
            {
                System.IO.File.WriteAllText(
                    System.IO.Path.Combine(Application.dataPath,
                        "Data/Prototype/SpriteCombat/WaveTable_A7.csv"),
                    "enemyId,count,spawnInterval\n" +
                    "ChairFigure,5,5.0\n" +
                    "ChairFigure,8,4.0\n" +
                    "ChairFigure,12,3.0\n",
                    System.Text.Encoding.UTF8);
            }
            AssetDatabase.ImportAsset(WaveCsvPath);
            var waveCsv = AssetDatabase.LoadAssetAtPath<TextAsset>(WaveCsvPath);

            AssetDatabase.SaveAssets();

            // ── Per-slot type ─────────────────────────────────────────────
            // A(0),B(1) = Melee / C(2),D(3) = Ranged
            for (int i = 0; i < slotComponents.Length; i++)
            {
                var slotSO = new SerializedObject(slotComponents[i]);
                slotSO.Update();
                slotSO.FindProperty("slotType").enumValueIndex = i < 2 ? 0 : 1;
                slotSO.ApplyModifiedPropertiesWithoutUndo();
            }

            // ── Scene controller ──────────────────────────────────────────
            var ctrlGo = new GameObject("SpriteCombatController");
            var ctrl   = ctrlGo.AddComponent<SpriteCombatPrototypeController>();

            var so = new SerializedObject(ctrl);
            so.Update();
            so.FindProperty("enemyPath")   .objectReferenceValue = wpPath;
            so.FindProperty("waveTableCsv").objectReferenceValue = waveCsv;

            var enemyTableProp = so.FindProperty("enemyDataTable");
            enemyTableProp.arraySize = 1;
            enemyTableProp.GetArrayElementAtIndex(0).objectReferenceValue = chairData;

            var charsProp = so.FindProperty("characters");
            charsProp.arraySize = 3;
            charsProp.GetArrayElementAtIndex(0).objectReferenceValue = seohaData;
            charsProp.GetArrayElementAtIndex(1).objectReferenceValue = irinData;
            charsProp.GetArrayElementAtIndex(2).objectReferenceValue = soaData;

            so.ApplyModifiedPropertiesWithoutUndo();

            // ── Save ──────────────────────────────────────────────────────
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();

            Debug.Log(
                "[BWN] A-7 Map scene created → " + ScenePath + "\n\n" +
                "데이터 에셋: Assets/Data/Prototype/SpriteCombat/\n" +
                "  ChairFigure.asset  Seoha.asset  Irin.asset  Soa.asset\n" +
                "  WaveTable_A7.csv  (웨이브 편집은 이 CSV에서)\n\n" +
                "씬 편집:\n" +
                "  웨이포인트/슬롯 위치 → Hierarchy에서 직접 드래그\n" +
                "  수치 변경 → 각 .asset 파일 Inspector\n\n" +
                "Next steps:\n" +
                "  1. BWN/Prototype/Setup Character → Seoha, Irin, Soa\n" +
                "  2. Enter Play Mode → 하단 카드에서 출전자 선택"
            );
        }

        // ── Helpers ────────────────────────────────────────────────────────

        static GameObject SaveAgentPrefab(string goName, string path, Sprite sq, float swu,
            Color color, bool enemy = false)
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                Debug.Log($"[BWN] {goName} prefab 이미 존재 — 유지 (스킨 보존)");
                return existing;
            }

            float scale = 1.92f / swu;
            var go = new GameObject(goName);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            go.transform.position   = new Vector3(999f, 999f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite       = sq;
            sr.color        = color;
            sr.sortingOrder = enemy ? 0 : 1;
            if (enemy)
            {
                go.AddComponent<SpriteHealth>();
                go.AddComponent<SpriteEnemyController>();
            }
            else
            {
                go.AddComponent<SpriteAgentController>();
            }
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            if (prefab == null)
                Debug.LogError($"[BWN] {goName} prefab 저장 실패: {path}");
            return prefab;
        }

        static T GetOrCreate<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            var instance = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(instance, path);
            return instance;
        }

        static GameObject MakeSprite(string name, Sprite sprite, Color color,
            int sortOrder, Vector3 pos, Vector3 scale)
        {
            var go = new GameObject(name);
            go.transform.position   = pos;
            go.transform.localScale = scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite       = sprite;
            sr.color        = color;
            sr.sortingOrder = sortOrder;
            return go;
        }

        static void EnsureFolder(string path)
        {
            string[] parts   = path.Split('/');
            string   current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
