using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Prototype.SpriteCombat
{
    /// <summary>
    /// Top-level orchestrator for the SpriteCombatPrototype scene.
    /// - Spawns enemy dummies along WaypointPath
    /// - Handles click-to-deploy / click-to-remove Seoha on DeploymentSlots
    /// - Tracks base HP and shows a minimal debug HUD
    /// </summary>
    public class SpriteCombatPrototypeController : MonoBehaviour
    {
        [Header("Path")]
        [SerializeField] WaypointPath enemyPath;

        [Header("Prefabs")]
        [SerializeField] GameObject enemyPrefab;
        [SerializeField] GameObject agentPrefab;   // fallback if slot has no own prefab assigned

        [Header("Wave")]
        [SerializeField] float spawnInterval = 5f;
        [SerializeField] int   totalEnemies  = 5;

        [Header("Base")]
        [SerializeField] int baseHp = 3;

        // ── Runtime ──────────────────────────────────────────────────────────
        DeploymentSlot[] slots;
        int   currentBaseHp;
        int   spawned;
        int   killed;
        int   removed;
        float spawnTimer = 1f;
        bool  gameOver;
        string resultMsg;

        void Start()
        {
            currentBaseHp = baseHp;
            slots = FindObjectsOfType<DeploymentSlot>();
        }

        void Update()
        {
            if (gameOver) return;

            HandleDeploymentClick();

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f && spawned < totalEnemies)
            {
                SpawnEnemy();
                spawnTimer = spawnInterval;
            }

            if (spawned >= totalEnemies && removed >= totalEnemies)
                EndGame(true);
        }

        // ── Deployment ────────────────────────────────────────────────────────

        void HandleDeploymentClick()
        {
            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Camera.main == null) return;

            Vector2 worldPos = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());
            Collider2D hit   = Physics2D.OverlapPoint(worldPos);
            if (hit == null) return;

            var slot = hit.GetComponent<DeploymentSlot>();
            if (slot != null) TryToggleDeploy(slot);
        }

        void TryToggleDeploy(DeploymentSlot slot)
        {
            if (slot.IsOccupied)
            {
                slot.RemoveAgent();
                return;
            }

            GameObject prefab = slot.AgentPrefab != null ? slot.AgentPrefab : agentPrefab;
            if (prefab == null)
            {
                Debug.LogWarning("[SpriteCombat] No agentPrefab on slot or controller.");
                return;
            }

            var go    = Instantiate(prefab, slot.transform.position, Quaternion.identity);
            var agent = go.GetComponent<SpriteAgentController>();
            if (agent == null)
            {
                Debug.LogWarning("[SpriteCombat] agentPrefab is missing SpriteAgentController.");
                Destroy(go);
                return;
            }

            go.AddComponent<SpriteAgentStress>();
            slot.PlaceAgent(agent);
        }

        // ── Enemy spawning ────────────────────────────────────────────────────

        void SpawnEnemy()
        {
            if (enemyPrefab == null || enemyPath == null)
            {
                Debug.LogWarning("[SpriteCombat] SpawnEnemy: enemyPrefab or enemyPath not assigned.");
                return;
            }

            var spawnPos = enemyPath.Count > 0 ? enemyPath.GetPosition(0) : Vector3.zero;
            var go       = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            var enemy    = go.GetComponent<SpriteEnemyController>();

            if (enemy == null)
            {
                Debug.LogWarning("[SpriteCombat] EnemyPrefab is missing SpriteEnemyController.");
                Destroy(go);
                return;
            }

            enemy.Init(enemyPath);
            enemy.OnReachedBase  += OnEnemyReachedBase;
            enemy.Health.OnDeath += OnEnemyKilled;
            spawned++;
        }

        void OnEnemyReachedBase()
        {
            removed++;
            currentBaseHp--;
            if (currentBaseHp <= 0) EndGame(false);
        }

        void OnEnemyKilled()
        {
            killed++;
            removed++;
        }

        void EndGame(bool won)
        {
            if (gameOver) return;
            gameOver  = true;
            resultMsg = won ? "CLEARED" : "BASE DESTROYED";
            Debug.Log($"[SpriteCombat] {resultMsg}");
        }

        // ── Debug HUD ────────────────────────────────────────────────────────

        void OnGUI()
        {
            var label = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            label.normal.textColor = Color.white;

            int deployed = 0;
            if (slots != null)
                foreach (var s in slots) if (s != null && s.IsOccupied) deployed++;

            GUILayout.BeginArea(new Rect(10, 10, 290, 360));
            GUILayout.Label($"Base HP  : {currentBaseHp} / {baseHp}",  label);
            GUILayout.Label($"Defeated : {killed} / {totalEnemies}",   label);
            GUILayout.Label($"Spawned  : {spawned} / {totalEnemies}",  label);
            GUILayout.Label($"Deployed : {deployed} / {(slots != null ? slots.Length : 0)}", label);

            if (gameOver)
            {
                GUILayout.Space(16);
                var result = new GUIStyle(GUI.skin.label)
                {
                    fontSize  = 34,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                };
                result.normal.textColor = resultMsg == "CLEARED" ? Color.green : Color.red;
                GUILayout.Label(resultMsg, result);
                GUILayout.Space(8);

                if (GUILayout.Button("Restart", GUILayout.Height(48)))
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            GUILayout.EndArea();

            // Bottom hint
            var hint = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 14,
                alignment = TextAnchor.LowerCenter,
            };
            hint.normal.textColor = new Color(1f, 1f, 0.5f, 0.8f);
            GUI.Label(new Rect(0, Screen.height - 36, Screen.width, 30),
                "Click slot to deploy / remove operator", hint);
        }
    }
}
