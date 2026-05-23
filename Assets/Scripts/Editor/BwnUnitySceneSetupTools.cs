using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.UI;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static class BwnUnitySceneSetupTools
{
    private static TMP_FontAsset _koreanFont;
    private const string BattleScenePath = "Assets/Scenes/BattleScene.unity";
    private const string PartySetupScenePath = "Assets/Scenes/PartySetup.unity";
    private const string PrefabDir = "Assets/Prefabs/UI";
    private const string SourceRoot = @"c:\Users\rkdql\Desktop\오토체스 프로젝트\프로젝트 (2)\resources";

    [MenuItem("BWN/Setup/Run Full Unity Scene Setup")]
    public static void RunFullSetup()
    {
        ImportArtAssets();
        EnsureKoreanTmpFont();
        CreateUiPrefabs();
        SetupBattleScene();
        SetupPartySetupScene();
        SetupBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("BWN Unity scene setup complete.");
    }

    [MenuItem("BWN/Setup/Import Art And Assign Sprites")]
    public static void ImportArtAssets()
    {
        EnsureFolder("Assets/Art");
        EnsureFolder("Assets/Art/Characters");
        EnsureFolder("Assets/Art/Enemies");
        EnsureFolder("Assets/Art/UI");

        CopySelectedPngs(Path.Combine(SourceRoot, "characters", "Remaster"), "Assets/Art/Characters", new[]
        {
            "서하.png",
            "유란.png",
            "이린.png",
            "세온.png",
            "연희.png",
            "화린.png",
            "소아.png",
        });

        CopySelectedPngs(Path.Combine(SourceRoot, "enemies"), "Assets/Art/Enemies", new[]
        {
            "chair-figure.png",
            "black-rain-afterimage.png",
            "closed-corridor.png",
            "boss-abuser-figure.png",
            "boss-abuser-figure-enraged.png",
        });

        AssetDatabase.Refresh();
        MarkSprites("Assets/Art/Characters");
        MarkSprites("Assets/Art/Enemies");
        MarkSprites("Assets/Art/UI");
        AssetDatabase.ImportAsset("Assets/Art", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);

        AssignAgentPortraits();
        AssignEnemyPortraits();
    }

    [MenuItem("BWN/Setup/Create UI Prefabs")]
    public static void CreateUiPrefabs()
    {
        EnsureFolder("Assets/Prefabs");
        EnsureFolder(PrefabDir);
        SavePrefab(CreateAgentCard(), $"{PrefabDir}/AgentCard.prefab");
        SavePrefab(CreateEnemyCard(), $"{PrefabDir}/EnemyCard.prefab");
        SavePrefab(CreateAgentSelectCard(), $"{PrefabDir}/AgentSelectCard.prefab");
        SavePrefab(CreatePartySlot(), $"{PrefabDir}/PartySlotUI.prefab");
    }

    [MenuItem("BWN/Setup/Setup Battle Scene UI")]
    public static void SetupBattleScene()
    {
        var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
        EnsureEventSystem();

        var controller = Object.FindAnyObjectByType<BattleSceneController>();
        var laneManager = Object.FindAnyObjectByType<LaneDefenseManager>();
        if (!controller || !laneManager)
        {
            Debug.LogError("BattleSceneController or LaneDefenseManager not found.");
            return;
        }

        laneManager.enemyDataPool = LoadAssets<EnemyData>("Assets/Data/Enemies")
            .Where(e => e.index >= 111 && e.index <= 113)
            .OrderBy(e => e.index)
            .ToList();

        var canvas = GetOrCreateCanvas("BattleCanvas");
        ClearChildren(canvas.transform);

        var root = Panel("Root", canvas.transform, new Color(0.04f, 0.05f, 0.07f, 0.92f));
        Stretch(root.GetComponent<RectTransform>());

        var roundText = Text("RoundText", root.transform, "라운드 1 / 8", 28, TextAlignmentOptions.Center);
        Anchor(roundText.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(280, 42));

        var laneHudGo = Panel("LaneHUD", root.transform, new Color(0.08f, 0.09f, 0.12f, 0.95f));
        Anchor(laneHudGo.GetComponent<RectTransform>(), new Vector2(0.02f, 0.22f), new Vector2(0.98f, 0.9f), Vector2.zero, Vector2.zero);
        var laneHud = laneHudGo.AddComponent<LaneHUD>();
        laneHud.roundText = roundText;

        var tabs = new GameObject("TabButtons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        tabs.transform.SetParent(laneHudGo.transform, false);
        Anchor(tabs.GetComponent<RectTransform>(), new Vector2(0.02f, 0.9f), new Vector2(0.36f, 0.98f), Vector2.zero, Vector2.zero);
        tabs.GetComponent<HorizontalLayoutGroup>().spacing = 8;
        tabs.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        foreach (var id in new[] { "A", "B", "C" })
        {
            var button = Button($"Lane{id}Button", tabs.transform, id);
            var image = button.GetComponent<Image>();
            laneHud.laneTabButtons.Add(button.GetComponent<Button>());
            laneHud.laneTabLabels.Add(button.GetComponentInChildren<TextMeshProUGUI>());
            laneHud.laneTabHighlight.Add(image);
        }

        laneHud.selectedLaneTitle = Text("SelectedLaneTitle", laneHudGo.transform, "[A] 구역", 26, TextAlignmentOptions.Left);
        Anchor(laneHud.selectedLaneTitle.rectTransform, new Vector2(0.04f, 0.82f), new Vector2(0.4f, 0.9f), Vector2.zero, Vector2.zero);
        laneHud.selectedLaneHint = Text("SelectedLaneHint", laneHudGo.transform, "전열/후열 대면 구역", 18, TextAlignmentOptions.Left);
        Anchor(laneHud.selectedLaneHint.rectTransform, new Vector2(0.42f, 0.82f), new Vector2(0.75f, 0.9f), Vector2.zero, Vector2.zero);

        var allyContainer = LayoutPanel("AllyCardContainer", laneHudGo.transform, new Color(0.1f, 0.12f, 0.16f, 0.9f), true, 10);
        Anchor(allyContainer.GetComponent<RectTransform>(), new Vector2(0.04f, 0.32f), new Vector2(0.48f, 0.78f), Vector2.zero, Vector2.zero);
        laneHud.allyCardContainer = allyContainer.transform;

        var enemyContainer = LayoutPanel("EnemyCardContainer", laneHudGo.transform, new Color(0.14f, 0.08f, 0.08f, 0.9f), true, 10);
        Anchor(enemyContainer.GetComponent<RectTransform>(), new Vector2(0.52f, 0.32f), new Vector2(0.96f, 0.78f), Vector2.zero, Vector2.zero);
        laneHud.enemyCardContainer = enemyContainer.transform;

        var resourcePanel = Panel("ResourcePanel", laneHudGo.transform, new Color(0.06f, 0.08f, 0.1f, 0.95f));
        Anchor(resourcePanel.GetComponent<RectTransform>(), new Vector2(0.04f, 0.06f), new Vector2(0.52f, 0.26f), Vector2.zero, Vector2.zero);
        laneHud.defenseText = Text("DefenseText", resourcePanel.transform, "방어선 200", 20, TextAlignmentOptions.Left);
        Anchor(laneHud.defenseText.rectTransform, new Vector2(0.04f, 0.55f), new Vector2(0.35f, 0.9f), Vector2.zero, Vector2.zero);
        laneHud.stabilityText = Text("StabilityText", resourcePanel.transform, "안정도 200", 20, TextAlignmentOptions.Left);
        Anchor(laneHud.stabilityText.rectTransform, new Vector2(0.36f, 0.55f), new Vector2(0.66f, 0.9f), Vector2.zero, Vector2.zero);
        laneHud.erosionText = Text("ErosionText", resourcePanel.transform, "침식도 0", 20, TextAlignmentOptions.Left);
        Anchor(laneHud.erosionText.rectTransform, new Vector2(0.68f, 0.55f), new Vector2(0.96f, 0.9f), Vector2.zero, Vector2.zero);
        laneHud.defenseBar = Slider("DefenseBar", resourcePanel.transform);
        Anchor(laneHud.defenseBar.GetComponent<RectTransform>(), new Vector2(0.04f, 0.18f), new Vector2(0.96f, 0.42f), Vector2.zero, Vector2.zero);

        laneHud.logText = Text("LogText", laneHudGo.transform, "", 17, TextAlignmentOptions.TopLeft);
        Anchor(laneHud.logText.rectTransform, new Vector2(0.56f, 0.06f), new Vector2(0.96f, 0.26f), Vector2.zero, Vector2.zero);

        laneHud.agentCardPrefab = LoadPrefabComponent<AgentCard>($"{PrefabDir}/AgentCard.prefab");
        laneHud.enemyCardPrefab = LoadPrefabComponent<EnemyCard>($"{PrefabDir}/EnemyCard.prefab");

        var actionGo = Panel("ActionBar", root.transform, new Color(0.07f, 0.08f, 0.1f, 0.98f));
        Anchor(actionGo.GetComponent<RectTransform>(), new Vector2(0.02f, 0.04f), new Vector2(0.98f, 0.18f), Vector2.zero, Vector2.zero);
        var actionBar = actionGo.AddComponent<ActionBar>();
        var actionLayout = actionGo.AddComponent<HorizontalLayoutGroup>();
        actionLayout.padding = new RectOffset(18, 18, 18, 18);
        actionLayout.spacing = 12;
        actionLayout.childForceExpandHeight = true;
        actionLayout.childForceExpandWidth = true;

        actionBar.basicButton = Button("BasicButton", actionGo.transform, "기본공격").GetComponent<Button>();
        actionBar.skill1Button = Button("Skill1Button", actionGo.transform, "스킬1").GetComponent<Button>();
        actionBar.ultButton = Button("UltButton", actionGo.transform, "궁극기").GetComponent<Button>();
        actionBar.autoToggleButton = Button("AutoToggleButton", actionGo.transform, "AUTO OFF").GetComponent<Button>();
        actionBar.basicLabel = actionBar.basicButton.GetComponentInChildren<TextMeshProUGUI>();
        actionBar.skill1Label = actionBar.skill1Button.GetComponentInChildren<TextMeshProUGUI>();
        actionBar.ultLabel = actionBar.ultButton.GetComponentInChildren<TextMeshProUGUI>();
        actionBar.autoLabel = actionBar.autoToggleButton.GetComponentInChildren<TextMeshProUGUI>();
        actionBar.ultHighlight = actionBar.ultButton.GetComponent<Image>();
        actionBar.skill1CdOverlay = Text("Skill1CdOverlay", actionBar.skill1Button.transform, "", 16, TextAlignmentOptions.Center);
        Stretch(actionBar.skill1CdOverlay.rectTransform);

        controller.laneHUD = laneHud;
        controller.actionBar = actionBar;
        EditorUtility.SetDirty(laneManager);
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    [MenuItem("BWN/Setup/Setup PartySetup Scene UI")]
    public static void SetupPartySetupScene()
    {
        var scene = EditorSceneManager.OpenScene(PartySetupScenePath, OpenSceneMode.Single);
        EnsureEventSystem();
        EnsureGameManager();

        var controller = Object.FindAnyObjectByType<PartySetupController>();
        if (!controller)
        {
            var go = new GameObject("PartySetupController");
            controller = go.AddComponent<PartySetupController>();
        }

        controller.allAgents = LoadAssets<AgentData>("Assets/Data/Agents").OrderBy(a => a.index).ToList();
        controller.allSkills = LoadAssets<SkillData>("Assets/Data/Skills").OrderBy(s => s.index).ToList();
        controller.stage = AssetDatabase.LoadAssetAtPath<StageData>("Assets/Data/Stages/Stage_ld-a7.asset");

        var canvas = GetOrCreateCanvas("PartySetupCanvas");
        ClearChildren(canvas.transform);
        var root = Panel("Root", canvas.transform, new Color(0.04f, 0.05f, 0.07f, 0.94f));
        Stretch(root.GetComponent<RectTransform>());

        var title = Text("Title", root.transform, "제8관측국 경계반 - 작전 편성", 30, TextAlignmentOptions.Left);
        Anchor(title.rectTransform, new Vector2(0.04f, 0.9f), new Vector2(0.7f, 0.98f), Vector2.zero, Vector2.zero);

        var agentList = LayoutPanel("AgentListPanel", root.transform, new Color(0.08f, 0.09f, 0.12f, 0.95f), false, 8);
        Anchor(agentList.GetComponent<RectTransform>(), new Vector2(0.04f, 0.16f), new Vector2(0.34f, 0.88f), Vector2.zero, Vector2.zero);
        controller.agentListContainer = agentList.transform;
        controller.agentSelectCardPrefab = LoadPrefabComponent<AgentSelectCard>($"{PrefabDir}/AgentSelectCard.prefab");

        var front = LayoutPanel("FrontSlots", root.transform, new Color(0.12f, 0.1f, 0.08f, 0.92f), true, 8);
        Anchor(front.GetComponent<RectTransform>(), new Vector2(0.38f, 0.58f), new Vector2(0.96f, 0.82f), Vector2.zero, Vector2.zero);
        var back = LayoutPanel("BackSlots", root.transform, new Color(0.08f, 0.1f, 0.12f, 0.92f), true, 8);
        Anchor(back.GetComponent<RectTransform>(), new Vector2(0.38f, 0.28f), new Vector2(0.96f, 0.52f), Vector2.zero, Vector2.zero);

        controller.frontSlots.Clear();
        controller.backSlots.Clear();
        controller.laneDropdowns.Clear();
        var slotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/PartySlotUI.prefab");
        if (!slotPrefab || !slotPrefab.GetComponent<PartySlotUI>())
        {
            Debug.LogError("PartySlotUI prefab missing or missing PartySlotUI component. Re-run Create UI Prefabs.");
            return;
        }
        for (int i = 0; i < 4; i++)
        {
            var slotObject = (GameObject)PrefabUtility.InstantiatePrefab(slotPrefab, front.transform);
            var slot = slotObject.GetComponent<PartySlotUI>();
            slot.name = $"FrontSlot_{i + 1}";
            controller.frontSlots.Add(slot);
            controller.laneDropdowns.Add(Dropdown($"FrontLane_{i + 1}", slot.transform));
        }
        for (int i = 0; i < 4; i++)
        {
            var slotObject = (GameObject)PrefabUtility.InstantiatePrefab(slotPrefab, back.transform);
            var slot = slotObject.GetComponent<PartySlotUI>();
            slot.name = $"BackSlot_{i + 1}";
            controller.backSlots.Add(slot);
            controller.laneDropdowns.Add(Dropdown($"BackLane_{i + 1}", slot.transform));
        }

        controller.partyCountText = Text("PartyCountText", root.transform, "0 / 8", 24, TextAlignmentOptions.Center);
        Anchor(controller.partyCountText.rectTransform, new Vector2(0.38f, 0.86f), new Vector2(0.52f, 0.9f), Vector2.zero, Vector2.zero);
        var start = Button("StartBattleButton", root.transform, "교전 개시");
        Anchor(start.GetComponent<RectTransform>(), new Vector2(0.76f, 0.08f), new Vector2(0.96f, 0.16f), Vector2.zero, Vector2.zero);
        controller.startBattleButton = start.GetComponent<Button>();
        controller.startButtonLabel = start.GetComponentInChildren<TextMeshProUGUI>();

        if (Application.isPlaying)
            controller.RebuildView();

        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    [MenuItem("BWN/Setup/Setup Build Settings")]
    public static void SetupBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(PartySetupScenePath, true),
            new EditorBuildSettingsScene(BattleScenePath, true),
        };
        Debug.Log("Build Settings updated: PartySetup, BattleScene.");
    }

    [MenuItem("BWN/Setup/Fix Current Scene EventSystem")]
    public static void FixCurrentSceneEventSystem()
    {
        EnsureEventSystem();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("EventSystem updated to InputSystemUIInputModule.");
    }

    private static GameObject CreateAgentCard()
    {
        var root = Panel("AgentCard", null, new Color(0.1f, 0.12f, 0.16f, 1f));
        root.AddComponent<LayoutElement>().preferredWidth = 220;
        var card = root.AddComponent<AgentCard>();
        card.portrait = Image("Portrait", root.transform, new Color(0.2f, 0.22f, 0.25f, 1f));
        Anchor(card.portrait.rectTransform, new Vector2(0.04f, 0.22f), new Vector2(0.34f, 0.94f), Vector2.zero, Vector2.zero);
        card.nameText = Text("NameText", root.transform, "요원", 18, TextAlignmentOptions.Left);
        Anchor(card.nameText.rectTransform, new Vector2(0.38f, 0.72f), new Vector2(0.96f, 0.94f), Vector2.zero, Vector2.zero);
        card.roleText = Text("RoleText", root.transform, "역할", 14, TextAlignmentOptions.Left);
        Anchor(card.roleText.rectTransform, new Vector2(0.38f, 0.58f), new Vector2(0.96f, 0.72f), Vector2.zero, Vector2.zero);
        card.hpBar = Slider("HpBar", root.transform);
        Anchor(card.hpBar.GetComponent<RectTransform>(), new Vector2(0.38f, 0.42f), new Vector2(0.96f, 0.54f), Vector2.zero, Vector2.zero);
        card.hpText = Text("HpText", root.transform, "HP", 13, TextAlignmentOptions.Center);
        Anchor(card.hpText.rectTransform, new Vector2(0.38f, 0.42f), new Vector2(0.96f, 0.54f), Vector2.zero, Vector2.zero);
        card.gaugeBar = Slider("GaugeBar", root.transform);
        Anchor(card.gaugeBar.GetComponent<RectTransform>(), new Vector2(0.38f, 0.27f), new Vector2(0.96f, 0.38f), Vector2.zero, Vector2.zero);
        card.gaugeText = Text("GaugeText", root.transform, "0", 12, TextAlignmentOptions.Center);
        Anchor(card.gaugeText.rectTransform, new Vector2(0.38f, 0.27f), new Vector2(0.96f, 0.38f), Vector2.zero, Vector2.zero);
        card.syncBar = Slider("SyncBar", root.transform);
        card.syncFill = card.syncBar.fillRect.GetComponent<Image>();
        Anchor(card.syncBar.GetComponent<RectTransform>(), new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.18f), Vector2.zero, Vector2.zero);
        card.syncLabel = Text("SyncLabel", root.transform, "냉정", 12, TextAlignmentOptions.Center);
        Anchor(card.syncLabel.rectTransform, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.18f), Vector2.zero, Vector2.zero);
        card.cdText = Text("CdText", root.transform, "", 12, TextAlignmentOptions.Right);
        Anchor(card.cdText.rectTransform, new Vector2(0.72f, 0.2f), new Vector2(0.96f, 0.32f), Vector2.zero, Vector2.zero);
        card.deadOverlay = Panel("DeadOverlay", root.transform, new Color(0, 0, 0, 0.55f));
        Stretch(card.deadOverlay.GetComponent<RectTransform>());
        card.deadOverlay.SetActive(false);
        card.turnHighlight = Panel("TurnHighlight", root.transform, new Color(1f, 0.82f, 0.25f, 0.18f));
        Stretch(card.turnHighlight.GetComponent<RectTransform>());
        card.turnHighlight.SetActive(false);
        return root;
    }

    private static GameObject CreateEnemyCard()
    {
        var root = Panel("EnemyCard", null, new Color(0.16f, 0.08f, 0.08f, 1f));
        root.AddComponent<LayoutElement>().preferredWidth = 180;
        var card = root.AddComponent<EnemyCard>();
        card.portrait = Image("Portrait", root.transform, new Color(0.22f, 0.12f, 0.12f, 1f));
        Anchor(card.portrait.rectTransform, new Vector2(0.04f, 0.28f), new Vector2(0.36f, 0.92f), Vector2.zero, Vector2.zero);
        card.nameText = Text("NameText", root.transform, "잔향체", 17, TextAlignmentOptions.Left);
        Anchor(card.nameText.rectTransform, new Vector2(0.4f, 0.68f), new Vector2(0.96f, 0.92f), Vector2.zero, Vector2.zero);
        card.distanceText = Text("DistanceText", root.transform, "거리 3", 14, TextAlignmentOptions.Left);
        Anchor(card.distanceText.rectTransform, new Vector2(0.4f, 0.48f), new Vector2(0.96f, 0.66f), Vector2.zero, Vector2.zero);
        card.hpBar = Slider("HpBar", root.transform);
        Anchor(card.hpBar.GetComponent<RectTransform>(), new Vector2(0.4f, 0.24f), new Vector2(0.96f, 0.38f), Vector2.zero, Vector2.zero);
        return root;
    }

    private static GameObject CreateAgentSelectCard()
    {
        var root = Panel("AgentSelectCard", null, new Color(0.1f, 0.12f, 0.16f, 1f));
        root.AddComponent<LayoutElement>().preferredHeight = 92;
        var card = root.AddComponent<AgentSelectCard>();
        card.selectButton = root.AddComponent<Button>();
        card.portrait = Image("Portrait", root.transform, new Color(0.2f, 0.22f, 0.25f, 1f));
        Anchor(card.portrait.rectTransform, new Vector2(0.03f, 0.12f), new Vector2(0.23f, 0.88f), Vector2.zero, Vector2.zero);
        card.nameText = Text("NameText", root.transform, "요원", 18, TextAlignmentOptions.Left);
        Anchor(card.nameText.rectTransform, new Vector2(0.28f, 0.5f), new Vector2(0.95f, 0.86f), Vector2.zero, Vector2.zero);
        card.roleText = Text("RoleText", root.transform, "역할", 14, TextAlignmentOptions.Left);
        Anchor(card.roleText.rectTransform, new Vector2(0.28f, 0.16f), new Vector2(0.95f, 0.48f), Vector2.zero, Vector2.zero);
        card.selectedOverlay = Panel("SelectedOverlay", root.transform, new Color(0.2f, 0.6f, 1f, 0.18f));
        Stretch(card.selectedOverlay.GetComponent<RectTransform>());
        card.selectedOverlay.SetActive(false);
        card.disabledOverlay = Panel("DisabledOverlay", root.transform, new Color(0, 0, 0, 0.5f));
        Stretch(card.disabledOverlay.GetComponent<RectTransform>());
        card.disabledOverlay.SetActive(false);
        return root;
    }

    private static GameObject CreatePartySlot()
    {
        var root = Panel("PartySlotUI", null, new Color(0.1f, 0.12f, 0.16f, 1f));
        root.AddComponent<LayoutElement>().preferredWidth = 180;
        var slot = root.AddComponent<PartySlotUI>();
        slot.portrait = Image("Portrait", root.transform, new Color(0.2f, 0.22f, 0.25f, 1f));
        Anchor(slot.portrait.rectTransform, new Vector2(0.05f, 0.28f), new Vector2(0.42f, 0.92f), Vector2.zero, Vector2.zero);
        slot.nameText = Text("NameText", root.transform, "비어 있음", 16, TextAlignmentOptions.Left);
        Anchor(slot.nameText.rectTransform, new Vector2(0.46f, 0.58f), new Vector2(0.95f, 0.9f), Vector2.zero, Vector2.zero);
        slot.rowLabel = Text("RowLabel", root.transform, "전", 14, TextAlignmentOptions.Left);
        Anchor(slot.rowLabel.rectTransform, new Vector2(0.46f, 0.38f), new Vector2(0.72f, 0.56f), Vector2.zero, Vector2.zero);
        slot.removeButton = Button("RemoveButton", root.transform, "X").GetComponent<Button>();
        Anchor(slot.removeButton.GetComponent<RectTransform>(), new Vector2(0.78f, 0.08f), new Vector2(0.96f, 0.32f), Vector2.zero, Vector2.zero);
        slot.emptyIndicator = Text("EmptyIndicator", root.transform, "+", 34, TextAlignmentOptions.Center).gameObject;
        Stretch(slot.emptyIndicator.GetComponent<RectTransform>());
        return root;
    }

    private static Canvas GetOrCreateCanvas(string name)
    {
        var existing = GameObject.Find(name)?.GetComponent<Canvas>();
        if (existing) return existing;
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    private static void EnsureEventSystem()
    {
        var eventSystems = Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None);
        var eventSystem = eventSystems.FirstOrDefault();
        GameObject go;
        if (eventSystem)
        {
            go = eventSystem.gameObject;
        }
        else
        {
            go = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));
        }

        foreach (var duplicate in eventSystems.Skip(1))
            Object.DestroyImmediate(duplicate.gameObject);

        var oldModule = go.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        if (oldModule)
            Object.DestroyImmediate(oldModule);

        var inputModule = go.GetComponent<InputSystemUIInputModule>();
        if (!inputModule)
            inputModule = go.AddComponent<InputSystemUIInputModule>();
        inputModule.AssignDefaultActions();
        go.transform.SetAsLastSibling();
    }

    private static void EnsureGameManager()
    {
        if (Object.FindAnyObjectByType<GameManager>()) return;
        new GameObject("GameManager").AddComponent<GameManager>();
    }

    private static GameObject Panel(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        if (parent) go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static GameObject LayoutPanel(string name, Transform parent, Color color, bool horizontal, int spacing)
    {
        var go = Panel(name, parent, color);
        if (horizontal)
        {
            var layout = go.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = spacing;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;
        }
        else
        {
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = spacing;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
        }
        go.AddComponent<ContentSizeFitter>();
        return go;
    }

    private static Image Image(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, string value, int size, TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        var koreanFont = EnsureKoreanTmpFont();
        if (koreanFont) text.font = koreanFont;
        text.color = Color.white;
        text.alignment = align;
        text.raycastTarget = false;
        return text;
    }

    private static GameObject Button(string name, Transform parent, string label)
    {
        var go = Panel(name, parent, new Color(0.14f, 0.18f, 0.24f, 1f));
        go.AddComponent<Button>();
        var labelText = Text("Label", go.transform, label, 20, TextAlignmentOptions.Center);
        Stretch(labelText.rectTransform);
        return go;
    }

    private static Slider Slider(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        var background = Image("Background", go.transform, new Color(0.1f, 0.1f, 0.12f, 1f));
        Stretch(background.rectTransform);
        var fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(go.transform, false);
        Stretch(fillArea.GetComponent<RectTransform>());
        var fill = Image("Fill", fillArea.transform, new Color(0.2f, 0.7f, 1f, 1f));
        Stretch(fill.rectTransform);
        var slider = go.GetComponent<Slider>();
        slider.transition = Selectable.Transition.None;
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.value = 1;
        slider.fillRect = fill.rectTransform;
        slider.targetGraphic = fill;
        return slider;
    }

    private static TMP_Dropdown Dropdown(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(TMP_Dropdown));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        Anchor(rect, new Vector2(0.05f, 0.04f), new Vector2(0.72f, 0.24f), Vector2.zero, Vector2.zero);
        go.GetComponent<Image>().color = new Color(0.14f, 0.18f, 0.24f, 1f);

        var label = Text("Label", go.transform, "A", 14, TextAlignmentOptions.Center);
        Stretch(label.rectTransform);

        var template = Panel("Template", go.transform, new Color(0.07f, 0.08f, 0.1f, 0.98f));
        var templateRect = template.GetComponent<RectTransform>();
        Anchor(templateRect, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, -76), new Vector2(0, 72));
        template.SetActive(false);
        var scrollRect = template.AddComponent<ScrollRect>();

        var viewport = Panel("Viewport", template.transform, new Color(0, 0, 0, 0));
        viewport.AddComponent<RectMask2D>();
        Stretch(viewport.GetComponent<RectTransform>());

        var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        content.transform.SetParent(viewport.transform, false);
        var contentRect = content.GetComponent<RectTransform>();
        Anchor(contentRect, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, new Vector2(0, 72));
        content.GetComponent<VerticalLayoutGroup>().childForceExpandHeight = false;
        content.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = true;
        content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var item = Panel("Item", content.transform, new Color(0.12f, 0.14f, 0.18f, 1f));
        item.AddComponent<Toggle>();
        item.AddComponent<LayoutElement>().preferredHeight = 24;
        var itemLabel = Text("Item Label", item.transform, "Option", 14, TextAlignmentOptions.Center);
        Stretch(itemLabel.rectTransform);

        scrollRect.viewport = viewport.GetComponent<RectTransform>();
        scrollRect.content = contentRect;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;

        var dropdown = go.GetComponent<TMP_Dropdown>();
        dropdown.template = templateRect;
        dropdown.captionText = label;
        dropdown.itemText = itemLabel;
        dropdown.options = new List<TMP_Dropdown.OptionData>
        {
            new("A"), new("B"), new("C")
        };
        return dropdown;
    }
    private static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 anchored, Vector2 size)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.anchoredPosition = anchored;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect)
    {
        Anchor(rect, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    private static void ClearChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(parent.GetChild(i).gameObject);
    }

    private static void SavePrefab(GameObject go, string path)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path))
            AssetDatabase.DeleteAsset(path);
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    private static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder)) return;
        var parts = folder.Split('/');
        var current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            var next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    private static void CopySelectedPngs(string source, string targetAssetFolder, IEnumerable<string> fileNames)
    {
        if (!Directory.Exists(source)) return;
        var targetFull = Path.GetFullPath(targetAssetFolder);
        Directory.CreateDirectory(targetFull);

        foreach (var fileName in fileNames)
        {
            var src = Path.Combine(source, fileName);
            if (!File.Exists(src)) continue;
            var dst = Path.Combine(targetFull, fileName);
            if (!File.Exists(dst)) File.Copy(src, dst);
        }
    }

    private static void MarkSprites(string assetFolder)
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { assetFolder }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!importer) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
    }

    private static TMP_FontAsset EnsureKoreanTmpFont()
    {
        if (_koreanFont && HasValidAtlas(_koreanFont)) return _koreanFont;

        EnsureFolder("Assets/Fonts");
        const string fontAssetPath = "Assets/Fonts/MalgunGothicDynamic.asset";
        _koreanFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontAssetPath);
        if (_koreanFont && HasValidAtlas(_koreanFont)) return _koreanFont;

        if (_koreanFont)
        {
            AssetDatabase.DeleteAsset(fontAssetPath);
            _koreanFont = null;
        }

        const string unityFontPath = "Assets/Fonts/malgun.ttf";
        string sourceFontPath = File.Exists(@"C:\Windows\Fonts\malgun.ttf")
            ? @"C:\Windows\Fonts\malgun.ttf"
            : @"C:\Windows\Fonts\malgunsl.ttf";

        if (!File.Exists(sourceFontPath))
        {
            Debug.LogWarning("Korean system font was not found. TMP text may show missing glyph squares.");
            return null;
        }

        string targetFullPath = Path.GetFullPath(unityFontPath);
        Directory.CreateDirectory(Path.GetDirectoryName(targetFullPath));
        if (!File.Exists(targetFullPath))
            File.Copy(sourceFontPath, targetFullPath);

        AssetDatabase.ImportAsset(unityFontPath, ImportAssetOptions.ForceUpdate);
        var font = AssetDatabase.LoadAssetAtPath<Font>(unityFontPath);
        if (!font)
        {
            Debug.LogWarning("Failed to import Korean font for TMP.");
            return null;
        }

        _koreanFont = TMP_FontAsset.CreateFontAsset(
            font,
            90,
            9,
            GlyphRenderMode.SDFAA,
            1024,
            1024,
            AtlasPopulationMode.Dynamic,
            true);

        _koreanFont.name = "MalgunGothicDynamic";
        _koreanFont.atlasPopulationMode = AtlasPopulationMode.Dynamic;

        AssetDatabase.CreateAsset(_koreanFont, fontAssetPath);

        var atlas = _koreanFont.atlasTexture;
        if (atlas)
        {
            atlas.name = "MalgunGothicDynamic Atlas";
            AssetDatabase.AddObjectToAsset(atlas, _koreanFont);
        }

        var material = _koreanFont.material;
        if (material)
        {
            material.name = "MalgunGothicDynamic Atlas Material";
            if (atlas) material.SetTexture(ShaderUtilities.ID_MainTex, atlas);
            AssetDatabase.AddObjectToAsset(material, _koreanFont);
        }

        EditorUtility.SetDirty(_koreanFont);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(fontAssetPath, ImportAssetOptions.ForceUpdate);
        _koreanFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontAssetPath);
        return _koreanFont;
    }

    private static bool HasValidAtlas(TMP_FontAsset fontAsset)
    {
        if (!fontAsset) return false;
        if (fontAsset.atlasTextures == null || fontAsset.atlasTextures.Length == 0) return false;
        var atlas = fontAsset.atlasTextures[0];
        return atlas != null && atlas.width > 0 && atlas.height > 0;
    }
    private static void AssignAgentPortraits()
    {
        foreach (var agent in LoadAssets<AgentData>("Assets/Data/Agents"))
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Characters/{agent.agentName}.png");
            if (!sprite) continue;
            agent.portrait = sprite;
            EditorUtility.SetDirty(agent);
        }
    }

    private static void AssignEnemyPortraits()
    {
        var map = new Dictionary<int, string>
        {
            { 101, "chair-figure.png" },
            { 102, "black-rain-afterimage.png" },
            { 103, "boss-abuser-figure.png" },
            { 104, "boss-abuser-figure.png" },
            { 111, "black-rain-afterimage.png" },
            { 112, "closed-corridor.png" },
            { 113, "chair-figure.png" },
        };
        foreach (var enemy in LoadAssets<EnemyData>("Assets/Data/Enemies"))
        {
            if (map.TryGetValue(enemy.index, out var file))
            {
                enemy.portrait = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Enemies/{file}");
                EditorUtility.SetDirty(enemy);
            }
            if (enemy.index == 104)
            {
                enemy.enragedPortrait = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Enemies/boss-abuser-figure-enraged.png");
                EditorUtility.SetDirty(enemy);
            }
        }
    }

    private static T LoadPrefabComponent<T>(string path) where T : Component
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        return prefab ? prefab.GetComponent<T>() : null;
    }
    private static List<T> LoadAssets<T>(string folder) where T : Object
    {
        return AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { folder })
            .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(asset => asset != null)
            .ToList();
    }
}





