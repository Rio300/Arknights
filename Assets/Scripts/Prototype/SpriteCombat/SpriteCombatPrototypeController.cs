using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Prototype.SpriteCombat
{
    public class SpriteCombatPrototypeController : MonoBehaviour
    {
        enum TargetState { None, Skill0, Skill1, Ult }

        struct SkillEffect
        {
            public Sprite  sprite;
            public Vector2 center;
            public float   w, h, angleDeg;
            public float   startTime, duration;
        }

        [Header("Path")]
        [SerializeField] WaypointPath enemyPath;

        [Header("Characters")]
        [SerializeField] AgentData[] characters;

        [Header("Wave")]
        [SerializeField] TextAsset   waveTableCsv;
        [SerializeField] EnemyData[] enemyDataTable;

        [Header("Base")]
        [SerializeField] int baseHp = 3;

        // ── Runtime ──────────────────────────────────────────────────────────
        DeploymentSlot[] slots;
        int  currentBaseHp;
        int  killed, removed;
        bool gameOver;
        string resultMsg;

        int  _selectedCard  = -1;
        Rect _barRect;
        Rect _skillPanelRect;

        SpriteAgentController _selectedAgent;

        // 타겟팅 상태
        TargetState           _targetState = TargetState.None;
        SpriteAgentController _targetAgent;
        Vector2               _targetMousePos;

        // 스킬 이펙트
        readonly List<SkillEffect> _activeEffects = new List<SkillEffect>();

        List<WaveRow> _waveRows     = new List<WaveRow>();
        int           _waveIdx      = 0;
        int           _waveSpawned  = 0;
        int           _totalSpawned = 0;
        int           _totalExpected;
        float         _spawnTimer = 1f;

        // ── UI Constants ──────────────────────────────────────────────────────
        const int CardW = 80, CardH = 104, CardGap = 12, BarPad = 16;
        const int BarH  = CardH + BarPad * 2;

        static readonly Color BarBg       = new Color(0.08f, 0.08f, 0.12f, 0.88f);
        static readonly Color CardNormal  = new Color(0.18f, 0.18f, 0.22f, 0.95f);
        static readonly Color CardSelected = new Color(0.90f, 0.78f, 0.18f, 0.95f);
        static readonly Color CardHover   = new Color(0.26f, 0.26f, 0.32f, 0.95f);

        // ── Lifecycle ─────────────────────────────────────────────────────────

        void Start()
        {
            currentBaseHp = baseHp;
            slots = FindObjectsByType<DeploymentSlot>(FindObjectsSortMode.None);

            _waveRows = WaveTableLoader.Load(waveTableCsv);
            if (_waveRows.Count == 0)
                Debug.LogWarning("[SpriteCombat] WaveTable CSV 없음 또는 비어 있음.");

            foreach (var row in _waveRows)
                _totalExpected += row.count;
        }

        void Update()
        {
            if (gameOver) return;
            UpdateSlotHighlights();
            HandleESC();
            HandleDeploymentClick();
            UpdateSpawn();

            if (_selectedAgent != null && !_selectedAgent.IsAlive)
            {
                if (_targetAgent == _selectedAgent) CancelTargeting();
                _selectedAgent = null;
            }
        }

        // ── Spawn ─────────────────────────────────────────────────────────────

        void UpdateSpawn()
        {
            if (_waveIdx >= _waveRows.Count)
            {
                if (_totalExpected > 0 && removed >= _totalExpected)
                    EndGame(true);
                return;
            }

            var row = _waveRows[_waveIdx];
            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer > 0f) return;

            SpawnEnemy(row);
            _waveSpawned++;
            _totalSpawned++;
            _spawnTimer = row.spawnInterval;

            if (_waveSpawned >= row.count)
            {
                _waveIdx++;
                _waveSpawned = 0;
                _spawnTimer  = 1f;
            }
        }

        void SpawnEnemy(WaveRow row)
        {
            EnemyData data = FindEnemyData(row.enemyId);
            if (data == null || data.prefab == null)
            {
                Debug.LogWarning($"[SpriteCombat] EnemyData 없음: '{row.enemyId}'");
                return;
            }
            if (enemyPath == null) return;

            var spawnPos = enemyPath.Count > 0 ? enemyPath.GetPosition(0) : Vector3.zero;
            var go       = Instantiate(data.prefab, spawnPos, Quaternion.identity);
            var enemy    = go.GetComponent<SpriteEnemyController>();
            if (enemy == null) { Destroy(go); return; }

            enemy.Init(enemyPath, data);
            enemy.OnReachedBase  += OnEnemyReachedBase;
            enemy.Health.OnDeath += OnEnemyKilled;
        }

        EnemyData FindEnemyData(string id)
        {
            if (enemyDataTable == null) return null;
            foreach (var d in enemyDataTable)
                if (d != null && d.id == id) return d;
            return null;
        }

        void OnEnemyReachedBase()
        {
            removed++;
            currentBaseHp--;
            if (currentBaseHp <= 0) EndGame(false);
        }

        void OnEnemyKilled() { killed++; removed++; }

        void EndGame(bool won)
        {
            if (gameOver) return;
            gameOver  = true;
            resultMsg = won ? "CLEARED" : "BASE DESTROYED";
            if (_targetState != TargetState.None) CancelTargeting();
            CancelSelection();
            Debug.Log($"[SpriteCombat] {resultMsg}");
        }

        // ── Selection ─────────────────────────────────────────────────────────

        void UpdateSlotHighlights()
        {
            if (slots == null) return;
            bool     selecting    = _selectedCard >= 0;
            SlotType selectedType = selecting ? characters[_selectedCard].slotType : SlotType.Melee;

            foreach (var s in slots)
            {
                if (s == null) continue;
                bool match = selectedType == SlotType.Hybrid
                    ? (s.Kind == SlotType.Melee || s.Kind == SlotType.Ranged || s.Kind == SlotType.Hybrid)
                    : (s.Kind == selectedType || s.Kind == SlotType.Hybrid);
                s.Highlighted = selecting && !s.IsOccupied && match;
            }
        }

        void HandleESC()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
            if (_targetState != TargetState.None)
                CancelTargeting();
            else
                CancelSelection();
        }

        void HandleDeploymentClick()
        {
            if (_targetState != TargetState.None) return;

            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Camera.main == null) return;

            Vector2 screenPos = mouse.position.ReadValue();
            if (IsMouseOverBar(screenPos) || IsMouseOverSkillPanel(screenPos)) return;

            Vector2    worldPos = Camera.main.ScreenToWorldPoint(screenPos);
            Collider2D hit      = Physics2D.OverlapPoint(worldPos);

            if (hit == null) { CancelSelection(); return; }
            var slot = hit.GetComponent<DeploymentSlot>();
            if (slot == null) { CancelSelection(); return; }

            TryToggleDeploy(slot);
        }

        bool IsMouseOverBar(Vector2 screenPos)
        {
            var guiPos = new Vector2(screenPos.x, Screen.height - screenPos.y);
            return _barRect.Contains(guiPos);
        }

        bool IsMouseOverSkillPanel(Vector2 screenPos)
        {
            var guiPos = new Vector2(screenPos.x, Screen.height - screenPos.y);
            return _skillPanelRect.Contains(guiPos);
        }

        void TryToggleDeploy(DeploymentSlot slot)
        {
            if (_selectedCard >= 0)
            {
                var data = characters[_selectedCard];

                bool slotOk = data.slotType == SlotType.Hybrid
                    ? (slot.Kind == SlotType.Melee || slot.Kind == SlotType.Ranged || slot.Kind == SlotType.Hybrid)
                    : (slot.Kind == data.slotType || slot.Kind == SlotType.Hybrid);
                if (!slotOk) { CancelSelection(); return; }

                if (!slot.IsOccupied)
                {
                    if (data.prefab == null)
                    {
                        Debug.LogWarning($"[SpriteCombat] {data.displayName} prefab 미할당.");
                        CancelSelection();
                        return;
                    }
                    var go    = Instantiate(data.prefab, slot.transform.position, Quaternion.identity);
                    var agent = go.GetComponent<SpriteAgentController>();
                    if (agent == null) { Destroy(go); CancelSelection(); return; }

                    agent.SetData(data);
                    var health = go.AddComponent<SpriteHealth>();
                    health.Init(data.maxHp);
                    agent.SetHealth(health);
                    agent.DeployedCardIndex = _selectedCard;
                    slot.PlaceAgent(agent);
                }
                CancelSelection();
            }
            else if (slot.IsOccupied)
            {
                _selectedAgent = (_selectedAgent == slot.Agent) ? null : slot.Agent;
            }
        }

        void CancelSelection() => _selectedCard = -1;

        // ── Targeting ─────────────────────────────────────────────────────────

        void StartTargeting(TargetState state)
        {
            if (_selectedAgent == null || !_selectedAgent.IsAlive) return;
            _targetState   = state;
            _targetAgent   = _selectedAgent;
            Time.timeScale = 0.1f;
        }

        void CancelTargeting()
        {
            _targetState   = TargetState.None;
            _targetAgent   = null;
            Time.timeScale = 1f;
        }

        void FireTargetedSkill(Vector2 mouseGuiPos)
        {
            if (_targetAgent == null || !_targetAgent.IsAlive) { CancelTargeting(); return; }

            switch (_targetState)
            {
                case TargetState.Skill0:
                {
                    var target = GetEnemyAtGuiPos(mouseGuiPos, 80f);
                    if (target == null) { CancelTargeting(); return; }
                    _targetAgent.UseSkill0(target);
                    float s0 = Screen.height * 0.15f;
                    TriggerEffect(_targetAgent.Data?.skill0EffectSprite,
                                  WorldToGuiPos(target.transform.position),
                                  s0 * 2f, s0, 0f, 0.75f);
                    break;
                }

                case TargetState.Skill1:
                {
                    Vector2 agentGui = WorldToGuiPos(_targetAgent.transform.position);
                    Vector2 dir      = (mouseGuiPos - agentGui).normalized;
                    Vector2 lineEnd  = agentGui + dir * 1200f;
                    var enemies = GetEnemiesOnLine(agentGui, lineEnd, 52f);
                    if (enemies.Count == 0) { CancelTargeting(); return; }
                    _targetAgent.UseSkill1(enemies);
                    Vector2 lineMid = (agentGui + lineEnd) * 0.5f;
                    float   lineLen = Vector2.Distance(agentGui, lineEnd);
                    float   angle   = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    TriggerEffect(_targetAgent.Data?.skill1EffectSprite,
                                  lineMid, lineLen, Screen.height * 0.12f, angle, 0.9f);
                    break;
                }

                case TargetState.Ult:
                {
                    var target = GetEnemyAtGuiPos(mouseGuiPos, 80f);
                    if (target == null) { CancelTargeting(); return; }
                    _targetAgent.UseUltimate(target);
                    float su = Screen.height * 0.33f;
                    TriggerEffect(_targetAgent.Data?.skillUltEffectSprite,
                                  WorldToGuiPos(target.transform.position),
                                  su * (640f / 360f), su, 0f, 1.2f);
                    break;
                }
            }

            CancelTargeting();
        }

        // ── GUI ───────────────────────────────────────────────────────────────

        void OnGUI()
        {
            DrawHUD();
            if (!gameOver) DrawDeployBar();
            if (!gameOver && _selectedAgent != null && _selectedAgent.IsAlive && _selectedAgent.HasSkills)
                DrawSkillPanel();
            DrawHint();
            if (_targetState != TargetState.None)
                DrawTargetingOverlay();
            DrawActiveEffects();
        }

        void DrawHUD()
        {
            var s = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            s.normal.textColor = Color.white;

            int deployed = 0;
            if (slots != null) foreach (var sl in slots) if (sl != null && sl.IsOccupied) deployed++;

            GUILayout.BeginArea(new Rect(10, 10, 290, 360));
            GUILayout.Label($"Base HP  : {currentBaseHp} / {baseHp}", s);
            GUILayout.Label($"Defeated : {killed} / {_totalExpected}", s);
            GUILayout.Label($"Spawned  : {_totalSpawned} / {_totalExpected}", s);
            GUILayout.Label($"Deployed : {deployed} / {(slots != null ? slots.Length : 0)}", s);

            if (gameOver)
            {
                GUILayout.Space(16);
                var rs = new GUIStyle(GUI.skin.label)
                {
                    fontSize  = 34,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                };
                rs.normal.textColor = resultMsg == "CLEARED" ? Color.green : Color.red;
                GUILayout.Label(resultMsg, rs);
                GUILayout.Space(8);
                if (GUILayout.Button("Restart", GUILayout.Height(48)))
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            GUILayout.EndArea();
        }

        void DrawDeployBar()
        {
            if (characters == null || characters.Length == 0) return;

            int   n    = characters.Length;
            int   barW = n * CardW + (n - 1) * CardGap + BarPad * 2;
            float barX = (Screen.width - barW) * 0.5f;
            float barY = Screen.height - BarH - 8f;
            _barRect   = new Rect(barX, barY, barW, BarH);

            DrawRect(_barRect, BarBg);

            var nameStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
            };
            var subStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 10,
                alignment = TextAnchor.MiddleCenter,
            };
            var badgeStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 9,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
            };

            for (int i = 0; i < n; i++)
            {
                var data = characters[i];
                if (data == null) continue;

                float cx       = barX + BarPad + i * (CardW + CardGap);
                float cy       = barY + BarPad;
                var   cardRect = new Rect(cx, cy, CardW, CardH);

                bool sel   = i == _selectedCard;
                bool hover = cardRect.Contains(Event.current.mousePosition);

                DrawRect(cardRect, sel ? CardSelected : (hover ? CardHover : CardNormal));

                Color stripe = data.slotType == SlotType.Melee   ? new Color(1f,   0.55f, 0.1f, 0.9f)
                             : data.slotType == SlotType.Ranged  ? new Color(0.3f, 0.65f, 1f,  0.9f)
                             :                                      new Color(0.7f, 0.4f,  1f,  0.9f);
                DrawRect(new Rect(cx, cy, 4f, CardH), stripe);

                float ph       = CardH * 0.58f;
                var   portRect = new Rect(cx + 5, cy + 5, CardW - 10, ph - 8);
                DrawRect(portRect, data.cardColor);
                DrawRect(new Rect(portRect.x, portRect.yMax - 10, portRect.width, 10),
                         new Color(0f, 0f, 0f, 0.35f));

                string badge   = data.slotType == SlotType.Melee   ? "근딜"
                               : data.slotType == SlotType.Ranged  ? "원딜"
                               :                                      "근/원";
                Color  badgeBg = data.slotType == SlotType.Melee   ? new Color(0.8f, 0.3f, 0f,   0.85f)
                               : data.slotType == SlotType.Ranged  ? new Color(0.1f, 0.4f, 0.9f, 0.85f)
                               :                                      new Color(0.5f, 0.2f, 0.9f, 0.85f);
                var badgeRect = new Rect(cx + CardW - 28, cy + 6, 24, 14);
                DrawRect(badgeRect, badgeBg);
                badgeStyle.normal.textColor = Color.white;
                GUI.Label(badgeRect, badge, badgeStyle);

                nameStyle.normal.textColor = sel ? Color.black : Color.white;
                GUI.Label(new Rect(cx, cy + ph, CardW, 22), data.displayName, nameStyle);

                int cnt = CountDeployed(i);
                subStyle.normal.textColor = sel
                    ? new Color(0.15f, 0.08f, 0f)
                    : (cnt > 0 ? new Color(0.5f, 1f, 0.6f) : new Color(0.55f, 0.55f, 0.55f));
                GUI.Label(new Rect(cx, cy + ph + 20, CardW, 16),
                          cnt > 0 ? $"배치 중 ×{cnt}" : "대기", subStyle);

                if (sel)
                {
                    GUI.color = new Color(1f, 0.95f, 0.4f, 1f);
                    GUI.Box(cardRect, GUIContent.none);
                    GUI.color = Color.white;
                }

                if (Event.current.type == EventType.MouseDown
                    && cardRect.Contains(Event.current.mousePosition))
                {
                    _selectedCard = sel ? -1 : i;
                    Event.current.Use();
                }
            }
        }

        // ── 스킬 패널 ─────────────────────────────────────────────────────────

        void DrawSkillPanel()
        {
            var agent = _selectedAgent;
            if (agent == null || agent.Data == null) return;

            const float panelW = 224f;
            float panelH       = BarH;
            float panelX       = Screen.width  - panelW - 12f;
            float panelY       = Screen.height - BarH   - 8f;
            _skillPanelRect    = new Rect(panelX, panelY, panelW, panelH);

            DrawRect(_skillPanelRect, new Color(0.06f, 0.08f, 0.14f, 0.93f));
            DrawRect(new Rect(panelX, panelY, panelW, 2f), new Color(0.25f, 0.65f, 1f, 0.9f));

            var titleSt = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold };
            titleSt.normal.textColor = Color.white;
            var labelSt = new GUIStyle(GUI.skin.label) { fontSize = 9 };

            string slotLabel = agent.Data.slotType == SlotType.Melee   ? "근딜"
                             : agent.Data.slotType == SlotType.Ranged  ? "원딜" : "근/원";
            GUI.Label(new Rect(panelX + 10, panelY + 6, panelW - 20, 20),
                      $"{agent.Data.displayName}  [{slotLabel}]", titleSt);

            float hp    = agent.Health != null ? agent.Health.Current / agent.Health.Max : 0f;
            float barX2 = panelX + 10;
            float barW2 = panelW - 20;
            labelSt.normal.textColor = new Color(0.6f, 0.6f, 0.6f);
            GUI.Label(new Rect(barX2, panelY + 26, 20, 12), "HP", labelSt);
            DrawRect(new Rect(barX2 + 20, panelY + 28, barW2 - 20, 6), new Color(0.08f, 0.08f, 0.08f));
            DrawRect(new Rect(barX2 + 20, panelY + 28, (barW2 - 20) * hp, 6),
                     hp < 0.3f ? Color.red : hp < 0.6f ? Color.yellow : new Color(0.2f, 0.9f, 0.3f));

            float gauge    = agent.SyncGauge / 100f;
            Color gaugeCol = agent.UltReady         ? Color.yellow
                           : agent.SyncGauge >= 67f ? new Color(1f, 0.5f, 0.1f)
                           : agent.SyncGauge >= 34f ? new Color(0.3f, 0.9f, 1f)
                           :                          new Color(0.3f, 0.5f, 1f);
            string zoneName = agent.UltReady         ? "폭발"
                            : agent.SyncGauge >= 67f ? "침식"
                            : agent.SyncGauge >= 34f ? "공명" : "냉정";
            labelSt.normal.textColor = gaugeCol;
            GUI.Label(new Rect(barX2, panelY + 38, 20, 12), "감응", labelSt);
            DrawRect(new Rect(barX2 + 20, panelY + 40, barW2 - 20, 6), new Color(0.08f, 0.08f, 0.08f));
            DrawRect(new Rect(barX2 + 20, panelY + 40, (barW2 - 20) * gauge, 6), gaugeCol);
            labelSt.normal.textColor = gaugeCol;
            GUI.Label(new Rect(barX2 + 20 + (barW2 - 20) * gauge + 2, panelY + 37, 40, 12),
                      $"{zoneName} {(int)agent.SyncGauge}%", labelSt);

            float btnY = panelY + 56;
            float btnH = 44f;
            float btnW = (panelW - 28) / 3f;
            float gap  = 4f;

            DrawSkillButton(panelX + 10,                  btnY, btnW, btnH,
                            agent.Data.skill0Name, "S1",
                            agent.Skill0CdLeft, agent.Data.skill0Cooldown,
                            new Color(0.1f, 0.35f, 0.7f), TargetState.Skill0);

            DrawSkillButton(panelX + 10 + (btnW + gap),   btnY, btnW, btnH,
                            agent.Data.skill1Name, "S2",
                            agent.Skill1CdLeft, agent.Data.skill1Cooldown,
                            new Color(0.45f, 0.15f, 0.7f), TargetState.Skill1);

            DrawUltButton(panelX + 10 + (btnW + gap) * 2, btnY, btnW, btnH, agent);

            float retreatY = panelY + 56 + btnH + 6;
            var   retreatR = new Rect(panelX + 10, retreatY, panelW - 20, 18);
            DrawRect(retreatR, new Color(0.45f, 0.1f, 0.1f, 0.85f));
            var retreatSt = new GUIStyle(GUI.skin.label)
                { fontSize = 9, alignment = TextAnchor.MiddleCenter };
            retreatSt.normal.textColor = new Color(1f, 0.55f, 0.55f);
            GUI.Label(retreatR, "■ 철수", retreatSt);

            if (Event.current.type == EventType.MouseDown
                && retreatR.Contains(Event.current.mousePosition))
            {
                RetreatSelectedAgent();
                Event.current.Use();
            }
        }

        void DrawSkillButton(float x, float y, float w, float h,
                             string skillName, string tag,
                             float cdLeft, float cdMax,
                             Color readyColor, TargetState targetState)
        {
            bool ready = cdLeft <= 0f;
            Color bg   = ready ? readyColor : new Color(0.14f, 0.14f, 0.18f, 0.9f);
            DrawRect(new Rect(x, y, w, h), bg);
            if (ready)
                DrawRect(new Rect(x, y, w, 1.5f), Color.white * 0.5f);

            var tagSt = new GUIStyle(GUI.skin.label) { fontSize = 8, alignment = TextAnchor.UpperLeft };
            tagSt.normal.textColor = ready ? new Color(0.7f, 1f, 1f) : new Color(0.35f, 0.35f, 0.4f);
            GUI.Label(new Rect(x + 3, y + 2, w, 12), tag, tagSt);

            var nameSt = new GUIStyle(GUI.skin.label) { fontSize = 9, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            nameSt.normal.textColor = ready ? Color.white : new Color(0.4f, 0.4f, 0.45f);
            GUI.Label(new Rect(x, y + 12, w, 20), skillName, nameSt);

            var cdSt = new GUIStyle(GUI.skin.label) { fontSize = 8, alignment = TextAnchor.LowerCenter };
            cdSt.normal.textColor = ready ? new Color(0.6f, 0.9f, 0.6f) : new Color(0.6f, 0.5f, 0.3f);
            GUI.Label(new Rect(x, y + h - 14, w, 12),
                      ready ? "HOLD" : $"{cdLeft:F0}s / {cdMax:F0}s", cdSt);

            if (_targetState == TargetState.None && ready
                && Event.current.type == EventType.MouseDown
                && new Rect(x, y, w, h).Contains(Event.current.mousePosition))
            {
                StartTargeting(targetState);
                Event.current.Use();
            }
        }

        void DrawUltButton(float x, float y, float w, float h, SpriteAgentController agent)
        {
            bool  ready = agent.UltReady;
            Color bg    = ready
                ? new Color(0.75f, 0.58f, 0.05f, 0.95f)
                : new Color(0.14f, 0.14f, 0.18f, 0.9f);
            DrawRect(new Rect(x, y, w, h), bg);
            if (ready)
            {
                DrawRect(new Rect(x, y, w, 1.5f), Color.yellow);
                DrawRect(new Rect(x, y + h - 1.5f, w, 1.5f), Color.yellow);
            }

            var tagSt = new GUIStyle(GUI.skin.label) { fontSize = 8, alignment = TextAnchor.UpperLeft };
            tagSt.normal.textColor = ready ? Color.yellow : new Color(0.35f, 0.35f, 0.4f);
            GUI.Label(new Rect(x + 3, y + 2, w, 12), "ULT", tagSt);

            var nameSt = new GUIStyle(GUI.skin.label) { fontSize = 9, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            nameSt.normal.textColor = ready ? Color.white : new Color(0.4f, 0.4f, 0.45f);
            GUI.Label(new Rect(x, y + 12, w, 20), agent.Data.skillUltName, nameSt);

            var cdSt = new GUIStyle(GUI.skin.label) { fontSize = 8, alignment = TextAnchor.LowerCenter };
            cdSt.normal.textColor = ready ? Color.yellow : new Color(0.5f, 0.4f, 0.2f);
            GUI.Label(new Rect(x, y + h - 14, w, 12),
                      ready ? "HOLD" : $"{(int)agent.SyncGauge}% / 100%", cdSt);

            if (_targetState == TargetState.None && ready
                && Event.current.type == EventType.MouseDown
                && new Rect(x, y, w, h).Contains(Event.current.mousePosition))
            {
                StartTargeting(TargetState.Ult);
                Event.current.Use();
            }
        }

        void RetreatSelectedAgent()
        {
            if (_selectedAgent == null || slots == null) return;
            foreach (var slot in slots)
            {
                if (slot != null && slot.Agent == _selectedAgent)
                {
                    slot.RemoveAgent();
                    break;
                }
            }
            _selectedAgent = null;
        }

        // ── 타겟팅 오버레이 ───────────────────────────────────────────────────

        void DrawTargetingOverlay()
        {
            if (_targetAgent == null || !_targetAgent.IsAlive) { CancelTargeting(); return; }

            // 마우스 위치 갱신 (모든 이벤트 타입에서)
            _targetMousePos = Event.current.mousePosition;

            // 우클릭 취소
            if (Event.current.type == EventType.MouseDown && Event.current.button == 1)
            {
                CancelTargeting();
                Event.current.Use();
                return;
            }

            // 마우스 버튼 뗌 → 발동
            if (Event.current.type == EventType.MouseUp && Event.current.button == 0)
            {
                FireTargetedSkill(_targetMousePos);
                Event.current.Use();
                return;
            }

            if (Event.current.type != EventType.Repaint) return;

            // 반투명 어두운 오버레이
            DrawRect(new Rect(0, 0, Screen.width, Screen.height), new Color(0f, 0f, 0.05f, 0.45f));

            Vector2 agentGui = WorldToGuiPos(_targetAgent.transform.position);

            if (_targetState == TargetState.Skill0 || _targetState == TargetState.Ult)
            {
                DrawSingleTargetOverlay(agentGui, _targetMousePos);
            }
            else if (_targetState == TargetState.Skill1)
            {
                DrawLineTargetOverlay(agentGui, _targetMousePos);
            }

            // 마우스 커서 원
            DrawCircleOutline(_targetMousePos, 18f, new Color(1f, 1f, 1f, 0.55f), 1.5f);

            // 힌트
            string hint = _targetState == TargetState.Skill1
                ? "방향 지정  —  버튼을 놓으면 발동   [우클릭 / ESC] 취소"
                : "대상 지정  —  버튼을 놓으면 발동   [우클릭 / ESC] 취소";

            var hintSt = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.UpperCenter };
            hintSt.normal.textColor = new Color(1f, 1f, 0.6f, 0.92f);
            GUI.Label(new Rect(0, Screen.height * 0.3f, Screen.width, 30), hint, hintSt);
        }

        void DrawSingleTargetOverlay(Vector2 agentGui, Vector2 mouseGui)
        {
            Color lineCol   = _targetState == TargetState.Ult
                ? new Color(1f, 0.85f, 0.1f, 0.85f)
                : new Color(0.2f, 0.75f, 1f, 0.85f);
            Color circleCol = lineCol;

            var nearest = GetEnemyAtGuiPos(mouseGui, 90f);
            if (nearest != null)
            {
                Vector2 enemyGui = WorldToGuiPos(nearest.transform.position);
                DrawLine(agentGui, enemyGui, lineCol, 2f);
                DrawCircleOutline(enemyGui, 32f, circleCol, 2.5f);

                // 추가: 전체 적 희미하게 표시
                foreach (var e in SpriteEnemyController.Active)
                {
                    if (e == null || !e.IsAlive || e == nearest) continue;
                    DrawCircleOutline(WorldToGuiPos(e.transform.position),
                                      28f, new Color(circleCol.r, circleCol.g, circleCol.b, 0.2f), 1f);
                }
            }
            else
            {
                // 조준선만 표시 (겨냥하는 방향으로)
                DrawLine(agentGui, mouseGui, new Color(lineCol.r, lineCol.g, lineCol.b, 0.3f), 1.5f);

                foreach (var e in SpriteEnemyController.Active)
                {
                    if (e == null || !e.IsAlive) continue;
                    DrawCircleOutline(WorldToGuiPos(e.transform.position),
                                      28f, new Color(circleCol.r, circleCol.g, circleCol.b, 0.25f), 1f);
                }
            }
        }

        void DrawLineTargetOverlay(Vector2 agentGui, Vector2 mouseGui)
        {
            if ((mouseGui - agentGui).magnitude < 2f) return;

            Vector2 dir     = (mouseGui - agentGui).normalized;
            Vector2 lineEnd = agentGui + dir * 1200f;

            Color lineCol = new Color(0.55f, 0.25f, 1f, 0.7f);
            DrawLine(agentGui, lineEnd, lineCol, 5f);

            // 라인 위 적 강조
            var onLine = GetEnemiesOnLine(agentGui, lineEnd, 52f);
            foreach (var e in SpriteEnemyController.Active)
            {
                if (e == null || !e.IsAlive) continue;
                bool hit = onLine.Contains(e);
                Color c  = hit
                    ? new Color(0.7f, 0.4f, 1f, 0.95f)
                    : new Color(0.55f, 0.25f, 1f, 0.2f);
                DrawCircleOutline(WorldToGuiPos(e.transform.position), hit ? 34f : 26f, c, hit ? 2.5f : 1f);
            }
        }

        // ── 타겟팅 헬퍼 ──────────────────────────────────────────────────────

        Vector2 WorldToGuiPos(Vector3 worldPos)
        {
            if (Camera.main == null) return Vector2.zero;
            Vector3 s = Camera.main.WorldToScreenPoint(worldPos);
            return new Vector2(s.x, Screen.height - s.y);
        }

        SpriteEnemyController GetEnemyAtGuiPos(Vector2 guiPos, float tolerance)
        {
            SpriteEnemyController nearest = null;
            float minDist = tolerance;
            foreach (var e in SpriteEnemyController.Active)
            {
                if (e == null || !e.IsAlive) continue;
                float d = Vector2.Distance(guiPos, WorldToGuiPos(e.transform.position));
                if (d < minDist) { minDist = d; nearest = e; }
            }
            return nearest;
        }

        List<SpriteEnemyController> GetEnemiesOnLine(Vector2 lineStart, Vector2 lineEnd, float tolerance)
        {
            var    result  = new List<SpriteEnemyController>();
            Vector2 dir    = lineEnd - lineStart;
            float   len    = dir.magnitude;
            if (len < 0.001f) return result;
            Vector2 normDir = dir / len;

            foreach (var e in SpriteEnemyController.Active)
            {
                if (e == null || !e.IsAlive) continue;
                Vector2 toEnemy   = WorldToGuiPos(e.transform.position) - lineStart;
                float   proj      = Vector2.Dot(toEnemy, normDir);
                if (proj < 0f) continue;
                Vector2 closest   = lineStart + normDir * proj;
                float   perpDist  = Vector2.Distance(WorldToGuiPos(e.transform.position), closest);
                if (perpDist <= tolerance) result.Add(e);
            }
            return result;
        }

        void DrawLine(Vector2 from, Vector2 to, Color color, float thickness)
        {
            if (Event.current.type != EventType.Repaint) return;
            Vector2 delta  = to - from;
            float   angle  = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            float   length = delta.magnitude;

            Matrix4x4 matBackup = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, from);
            DrawRect(new Rect(from.x, from.y - thickness * 0.5f, length, thickness), color);
            GUI.matrix = matBackup;
        }

        void DrawCircleOutline(Vector2 center, float radius, Color color, float thickness = 2f)
        {
            if (Event.current.type != EventType.Repaint) return;
            const int segments = 20;
            for (int i = 0; i < segments; i++)
            {
                float a0 = i       * (Mathf.PI * 2f / segments);
                float a1 = (i + 1) * (Mathf.PI * 2f / segments);
                Vector2 p0 = center + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * radius;
                Vector2 p1 = center + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * radius;
                DrawLine(p0, p1, color, thickness);
            }
        }

        // ── Hint ─────────────────────────────────────────────────────────────

        void DrawHint()
        {
            if (_targetState != TargetState.None) return;

            var s = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 14,
                alignment = TextAnchor.LowerCenter,
            };
            s.normal.textColor = new Color(1f, 1f, 0.5f, 0.8f);

            string txt = "";
            if (!gameOver)
            {
                if (_selectedCard >= 0 && characters[_selectedCard] != null)
                {
                    var data  = characters[_selectedCard];
                    string ks = data.slotType == SlotType.Melee   ? "주황(근딜)"
                               : data.slotType == SlotType.Ranged  ? "파랑(원딜)"
                               :                                      "주황(근딜) 또는 파랑(원딜) 슬롯";
                    txt = $"{data.displayName} — {ks} 선택  [ESC] 취소";
                }
                else if (_selectedAgent != null)
                    txt = $"{_selectedAgent.Data?.displayName} 선택됨 — 스킬 버튼을 누르고 있다가 놓으면 발동";
                else
                    txt = "하단 카드에서 출전자를 선택하세요 · 배치된 유닛 클릭 시 스킬 패널 표시";
            }
            GUI.Label(new Rect(0, Screen.height - BarH - 36, Screen.width, 30), txt, s);
        }

        // ── 스킬 이펙트 ──────────────────────────────────────────────────────

        void TriggerEffect(Sprite sprite, Vector2 center, float w, float h, float angleDeg, float duration)
        {
            if (sprite == null) return;
            _activeEffects.Add(new SkillEffect
            {
                sprite    = sprite,
                center    = center,
                w         = w,  h = h,
                angleDeg  = angleDeg,
                startTime = Time.unscaledTime,
                duration  = duration,
            });
        }

        void DrawActiveEffects()
        {
            if (Event.current.type != EventType.Repaint) return;
            for (int i = _activeEffects.Count - 1; i >= 0; i--)
            {
                var   fx      = _activeEffects[i];
                float elapsed = Time.unscaledTime - fx.startTime;
                if (elapsed >= fx.duration) { _activeEffects.RemoveAt(i); continue; }
                float alpha = 1f - elapsed / fx.duration;
                DrawEffectSprite(fx, alpha);
            }
        }

        void DrawEffectSprite(SkillEffect fx, float alpha)
        {
            Rect uvRect   = GetSpriteUVRect(fx.sprite);
            Rect drawRect = new Rect(fx.center.x - fx.w * 0.5f, fx.center.y - fx.h * 0.5f, fx.w, fx.h);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            if (Mathf.Abs(fx.angleDeg) > 0.5f)
            {
                Matrix4x4 mat = GUI.matrix;
                GUIUtility.RotateAroundPivot(fx.angleDeg, fx.center);
                GUI.DrawTextureWithTexCoords(drawRect, fx.sprite.texture, uvRect);
                GUI.matrix = mat;
            }
            else
            {
                GUI.DrawTextureWithTexCoords(drawRect, fx.sprite.texture, uvRect);
            }
            GUI.color = Color.white;
        }

        static Rect GetSpriteUVRect(Sprite s)
        {
            return new Rect(
                s.textureRect.x     / s.texture.width,
                s.textureRect.y     / s.texture.height,
                s.textureRect.width / s.texture.width,
                s.textureRect.height / s.texture.height
            );
        }

        // ── Util ─────────────────────────────────────────────────────────────

        void DrawRect(Rect r, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        int CountDeployed(int cardIndex)
        {
            if (slots == null) return 0;
            int cnt = 0;
            foreach (var s in slots)
                if (s != null && s.IsOccupied && s.Agent != null
                    && s.Agent.DeployedCardIndex == cardIndex)
                    cnt++;
            return cnt;
        }
    }
}
