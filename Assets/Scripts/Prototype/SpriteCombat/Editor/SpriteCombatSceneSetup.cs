using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor-only — lives in an Editor folder, never included in builds.
namespace Prototype.SpriteCombat.Editor
{
    /// <summary>
    /// Menu: BWN ▶ Prototype ▶ Setup A-7 Map
    ///
    /// Rebuilds SpriteCombatPrototype.unity as the A-7 잔향 복도 test map:
    ///   - L-shaped enemy path with 4 waypoints (spawn → bend → goal)
    ///   - 4 deployment slots with click-to-deploy Seoha interaction
    ///   - EnemyDummy prefab (unchanged) + SeohaDummy prefab (deployable)
    ///   - Visual floor strips + goal/spawn markers
    ///   - All Gizmos wired: path (orange arrows), slots (diamond), agent range (green)
    ///
    /// Map layout (orthographic size 5, camera at y=-0.7):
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
        const string EnemyPrefabPath = "Assets/Prefabs/Prototype/EnemyDummy.prefab";
        const string SeohaPrefabPath = "Assets/Prefabs/Prototype/SeohaDummy.prefab";
        const string IrinPrefabPath  = "Assets/Prefabs/Prototype/IrinDummy.prefab";
        const string SoaPrefabPath   = "Assets/Prefabs/Prototype/SoaDummy.prefab";
        const string BgPath          = "Assets/Art/Backgrounds/Chapter01/chapter01_small_school_defense_bg.png";

        const float CamOrthoSize = 5.5f;
        const float CamAspect    = 16f / 9f;
        // Camera center Y = -0.7  (midpoint of lower -2.2 and upper 0.8 corridors)
        static readonly Vector3 CamCenter = new Vector3(0f, -0.7f, 0f);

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

        // Returns true on success.  bgGo must already have a SpriteRenderer.
        static bool ApplyBgSprite(GameObject bgGo)
        {
            var importer = AssetImporter.GetAtPath(BgPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError("[BWN] Background PNG 없음: " + BgPath);
                return false;
            }

            importer.textureType      = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled    = false;
            importer.filterMode       = FilterMode.Bilinear;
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

            // Scale to fill camera view (cover, not fit — prevents black bars)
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
        //  Camera orthographic size 5.5, aspect 16:9 → visible x ≈ [-9.78, 9.78]
        //  OrthoSize 5.5: 192×192 sprite at 100 PPU → 15% of 1080 screen height (target 12-18%)
        //  Lower corridor:  y = -2.2
        //  Upper corridor:  y =  0.8
        //  Vertical bend:   x =  0

        static readonly Vector3[] WaypointPositions =
        {
            new Vector3( 8.5f, -2.2f, 0f),   // WP0  Spawn  (green)
            new Vector3( 0f,   -2.2f, 0f),   // WP1  Bend bottom
            new Vector3( 0f,    0.8f, 0f),   // WP2  Bend top
            new Vector3(-8.5f,  0.8f, 0f),   // WP3  Goal   (red)
        };
        static readonly string[] WaypointNames = { "WP_Spawn", "WP_BendBottom", "WP_BendTop", "WP_Goal" };

        // Slots sit above/beside each corridor section so Seoha overlooks enemies.
        static readonly Vector3[] SlotPositions =
        {
            new Vector3( 5.5f, -0.9f, 0f),   // Slot A – above lower-right corridor
            new Vector3( 2.0f, -0.9f, 0f),   // Slot B – above lower corridor near bend
            new Vector3(-2.5f,  2.1f, 0f),   // Slot C – above upper corridor
            new Vector3(-6.0f,  2.1f, 0f),   // Slot D – above upper corridor near goal
        };
        static readonly string[] SlotNames = { "Slot_A", "Slot_B", "Slot_C", "Slot_D" };

        // ── Menu entry ──────────────────────────────────────────────────────

        [MenuItem("BWN/Prototype/Setup A-7 Map")]
        static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Built-in white square sprite used for all placeholder visuals.
            var sq = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

            // UISprite's native world size at localScale 1 depends on its actual PPU.
            // Compute the localScale needed to achieve a target world-unit size.
            float swu = sq.rect.height / sq.pixelsPerUnit;   // world units at scale (1,1,1)
            Vector3 WS(float wu) => new Vector3(wu / swu, wu / swu, 1f);
            Vector3 WS2(float wuX, float wuY) => new Vector3(wuX / swu, wuY / swu, 1f);
            Debug.Log($"[BWN] UISprite: {(int)sq.rect.height}px @ {sq.pixelsPerUnit}PPU = {swu:F4} world units/scale");

            // ── Camera ────────────────────────────────────────────────────
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam   = camGo.AddComponent<Camera>();
            cam.orthographic     = true;
            cam.orthographicSize = 5.5f;
            // Center camera between lower (y=-2.2) and upper (y=0.8) corridors.
            cam.transform.position = new Vector3(0f, -0.7f, -10f);
            cam.clearFlags     = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.13f);
            camGo.AddComponent<AudioListener>();

            // ── Background ───────────────────────────────────────────────
            var bgGo = MakeSprite("Background", sq, new Color(0.10f, 0.11f, 0.16f), -10,
                CamCenter, WS2(25f, 14f));
            // Replace placeholder with real PNG if available.
            ApplyBgSprite(bgGo);

            // ── Floor strips ─────────────────────────────────────────────
            MakeSprite("Floor_Lower", sq, new Color(0.22f, 0.26f, 0.32f), -5,
                new Vector3(4.25f, -2.6f, 0f), WS2(9f, 0.7f));

            MakeSprite("Floor_Connector", sq, new Color(0.20f, 0.24f, 0.30f), -5,
                new Vector3(0f, -0.7f, 0f), WS2(1.2f, 3.4f));

            MakeSprite("Floor_Upper", sq, new Color(0.22f, 0.26f, 0.32f), -5,
                new Vector3(-4.25f, 0.4f, 0f), WS2(9f, 0.7f));

            // ── Goal & Spawn markers ──────────────────────────────────────
            MakeSprite("Marker_Goal", sq, new Color(0.75f, 0.18f, 0.18f), -4,
                new Vector3(-8.5f, 0.8f, 0f), WS2(0.8f, 1.5f));

            MakeSprite("Marker_Spawn", sq, new Color(0.25f, 0.35f, 0.25f), -4,
                new Vector3(8.5f, -2.2f, 0f), WS2(0.8f, 1.5f));

            // ── Waypoint path ─────────────────────────────────────────────
            var pathGo  = new GameObject("EnemyWaypointPath");
            var wpPath  = pathGo.AddComponent<WaypointPath>();

            var wpTransforms = new Transform[WaypointPositions.Length];
            for (int i = 0; i < WaypointPositions.Length; i++)
            {
                var wp = new GameObject(WaypointNames[i]);
                wp.transform.SetParent(pathGo.transform, worldPositionStays: false);
                wp.transform.position = WaypointPositions[i];
                wpTransforms[i] = wp.transform;
            }

            var pathSO      = new SerializedObject(wpPath);
            var wpListProp  = pathSO.FindProperty("waypoints");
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

                // Sprite visual: scale to 0.9 × 0.9 world units
                var sr         = slotGo.AddComponent<SpriteRenderer>();
                sr.sprite       = sq;
                sr.color        = new Color(1f, 0.85f, 0f, 0.55f);
                sr.sortingOrder = -1;
                slotGo.transform.localScale = WS(0.9f);

                // Collider in local space compensates for localScale so world size = 0.9 × 0.9
                var col  = slotGo.AddComponent<BoxCollider2D>();
                col.size = new Vector2(swu, swu);

                slotComponents[i] = slotGo.AddComponent<DeploymentSlot>();
            }

            // ── EnemyDummy prefab ─────────────────────────────────────────
            AssetDatabase.Refresh();   // flush folder creation before saving prefabs

            var enemyInScene = MakeSprite("EnemyDummy", sq, new Color(1.00f, 0.33f, 0.33f), 0,
                new Vector3(999f, 999f, 0f), WS(1.92f));
            enemyInScene.AddComponent<SpriteHealth>();
            enemyInScene.AddComponent<SpriteEnemyController>();

            var enemyPrefab = PrefabUtility.SaveAsPrefabAsset(enemyInScene, EnemyPrefabPath);
            Object.DestroyImmediate(enemyInScene);

            // ── SeohaDummy prefab (deployable agent, slots A + B) ────────
            var seohaInScene = MakeSprite("SeohaDummy", sq, new Color(0.40f, 0.75f, 1.00f), 1,
                new Vector3(999f, 999f, 0f), WS(1.92f));
            seohaInScene.AddComponent<SpriteAgentController>();

            var seohaPrefab = PrefabUtility.SaveAsPrefabAsset(seohaInScene, SeohaPrefabPath);
            Object.DestroyImmediate(seohaInScene);

            if (seohaPrefab == null)
                Debug.LogError("[BWN] SeohaDummy prefab 저장 실패. 'BWN/Prototype/Create Seoha Prefab' 메뉴를 별도로 실행하세요.");

            // ── IrinDummy prefab (deployable agent, slot B) ──────────────
            var irinInScene = MakeSprite("IrinDummy", sq, new Color(1.00f, 0.60f, 0.80f), 1,
                new Vector3(999f, 999f, 0f), WS(1.92f));
            irinInScene.AddComponent<SpriteAgentController>();

            var irinPrefab = PrefabUtility.SaveAsPrefabAsset(irinInScene, IrinPrefabPath);
            Object.DestroyImmediate(irinInScene);

            if (irinPrefab == null)
                Debug.LogError("[BWN] IrinDummy prefab 저장 실패. 'BWN/Prototype/Create Irin Prefab' 메뉴를 별도로 실행하세요.");

            // ── SoaDummy prefab (deployable agent, slot C) ────────────────
            var soaInScene = MakeSprite("SoaDummy", sq, new Color(0.80f, 0.60f, 1.00f), 1,
                new Vector3(999f, 999f, 0f), WS(1.92f));
            soaInScene.AddComponent<SpriteAgentController>();

            var soaPrefab = PrefabUtility.SaveAsPrefabAsset(soaInScene, SoaPrefabPath);
            Object.DestroyImmediate(soaInScene);

            if (soaPrefab == null)
                Debug.LogError("[BWN] SoaDummy prefab 저장 실패. 'BWN/Prototype/Create Soa Prefab' 메뉴를 별도로 실행하세요.");

            // ── Per-slot prefab assignment: A=Seoha, B=Irin, C=Soa, D=Seoha
            var slotPrefabs = new GameObject[] { seohaPrefab, irinPrefab, soaPrefab, seohaPrefab };
            for (int i = 0; i < slotComponents.Length; i++)
            {
                var slotSO = new SerializedObject(slotComponents[i]);
                slotSO.Update();
                slotSO.FindProperty("_agentPrefab").objectReferenceValue =
                    i < slotPrefabs.Length ? slotPrefabs[i] : seohaPrefab;
                slotSO.ApplyModifiedPropertiesWithoutUndo();
            }

            // ── Scene controller ──────────────────────────────────────────
            var ctrlGo = new GameObject("SpriteCombatController");
            var ctrl   = ctrlGo.AddComponent<SpriteCombatPrototypeController>();

            var so = new SerializedObject(ctrl);
            so.Update();
            so.FindProperty("enemyPath")   .objectReferenceValue = wpPath;
            so.FindProperty("enemyPrefab") .objectReferenceValue = enemyPrefab;
            so.FindProperty("agentPrefab") .objectReferenceValue = seohaPrefab;   // fallback
            so.ApplyModifiedPropertiesWithoutUndo();

            // ── Save ──────────────────────────────────────────────────────
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();

            Debug.Log(
                "[BWN] A-7 Map scene created → " + ScenePath + "\n\n" +
                "Layout:\n" +
                "  Spawn  (8.5, -2.2)  →  BendBottom  (0, -2.2)\n" +
                "         →  BendTop   (0,  0.8)  →  Goal  (-8.5, 0.8)\n\n" +
                "Slots: A(5.5,-0.9)=Seoha  B(2.0,-0.9)=Irin\n" +
                "       C(-2.5,2.1)=Soa   D(-6.0,2.1)=Seoha\n\n" +
                "Next steps:\n" +
                "  1. BWN/Prototype/Remove White Bg → Seoha, Irin, Soa\n" +
                "  2. BWN/Prototype/Setup Character → Seoha, Irin, Soa\n" +
                "  3. Enter Play Mode → click slots to deploy each operator"
            );
        }

        // ── Standalone prefab creator ──────────────────────────────────────

        /// <summary>
        /// Fallback if Setup A-7 Map failed to save SeohaDummy.prefab.
        /// Safe to re-run at any time — overwrites the existing prefab.
        /// </summary>
        [MenuItem("BWN/Prototype/Create Seoha Prefab")]
        static void CreateSeohaPrefab()
        {
            EnsureFolder(PrefabDir);
            AssetDatabase.Refresh();

            var sq = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

            var go = new GameObject("SeohaDummy");
            float _swu = sq.rect.height / sq.pixelsPerUnit;
            go.transform.localScale = new Vector3(1.92f / _swu, 1.92f / _swu, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite       = sq;
            sr.color        = new Color(0.40f, 0.75f, 1.00f);
            sr.sortingOrder = 1;
            go.AddComponent<SpriteAgentController>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, SeohaPrefabPath);
            Object.DestroyImmediate(go);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (prefab != null)
            {
                Debug.Log("[BWN] SeohaDummy.prefab 생성 완료 → " + SeohaPrefabPath +
                          "\nSpriteCombatController의 Agent Prefab 슬롯에 드래그하세요.");
                EditorGUIUtility.PingObject(prefab);
            }
            else
            {
                Debug.LogError("[BWN] SeohaDummy.prefab 저장 실패. Assets/Prefabs/Prototype 폴더를 확인하세요.");
            }
        }

        [MenuItem("BWN/Prototype/Create Soa Prefab")]
        static void CreateSoaPrefab()
        {
            EnsureFolder(PrefabDir);
            AssetDatabase.Refresh();

            var sq = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

            var go = new GameObject("SoaDummy");
            float _swu = sq.rect.height / sq.pixelsPerUnit;
            go.transform.localScale = new Vector3(1.92f / _swu, 1.92f / _swu, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite       = sq;
            sr.color        = new Color(0.80f, 0.60f, 1.00f);
            sr.sortingOrder = 1;
            go.AddComponent<SpriteAgentController>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, SoaPrefabPath);
            Object.DestroyImmediate(go);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (prefab != null)
            {
                Debug.Log("[BWN] SoaDummy.prefab 생성 완료 → " + SoaPrefabPath);
                EditorGUIUtility.PingObject(prefab);
            }
            else
            {
                Debug.LogError("[BWN] SoaDummy.prefab 저장 실패.");
            }
        }

        [MenuItem("BWN/Prototype/Create Irin Prefab")]
        static void CreateIrinPrefab()
        {
            EnsureFolder(PrefabDir);
            AssetDatabase.Refresh();

            var sq = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

            var go = new GameObject("IrinDummy");
            float _swu = sq.rect.height / sq.pixelsPerUnit;
            go.transform.localScale = new Vector3(1.92f / _swu, 1.92f / _swu, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite       = sq;
            sr.color        = new Color(1.00f, 0.60f, 0.80f);
            sr.sortingOrder = 1;
            go.AddComponent<SpriteAgentController>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, IrinPrefabPath);
            Object.DestroyImmediate(go);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (prefab != null)
            {
                Debug.Log("[BWN] IrinDummy.prefab 생성 완료 → " + IrinPrefabPath);
                EditorGUIUtility.PingObject(prefab);
            }
            else
            {
                Debug.LogError("[BWN] IrinDummy.prefab 저장 실패.");
            }
        }

        // ── Helpers ────────────────────────────────────────────────────────

        static GameObject MakeSprite(string name, Sprite sprite, Color color,
            int sortOrder, Vector3 pos, Vector3 scale)
        {
            var go          = new GameObject(name);
            go.transform.position   = pos;
            go.transform.localScale = scale;
            var sr          = go.AddComponent<SpriteRenderer>();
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
