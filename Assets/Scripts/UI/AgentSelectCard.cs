using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AgentSelectCard : MonoBehaviour
{
    public Image portrait;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI roleText;
    public Button selectButton;
    public GameObject selectedOverlay;
    public GameObject disabledOverlay;

    public AgentData Data { get; private set; }

    public void Init(AgentData data, System.Action<AgentData> onClick)
    {
        Data = data;
        if (nameText) nameText.text = data.agentName;
        if (roleText) roleText.text = data.role;
        if (portrait && data.portrait) portrait.sprite = data.portrait;

        selectButton?.onClick.RemoveAllListeners();
        selectButton?.onClick.AddListener(() => onClick?.Invoke(data));
    }

    public void SetState(bool inParty, bool full)
    {
        if (selectedOverlay) selectedOverlay.SetActive(inParty);
        if (disabledOverlay) disabledOverlay.SetActive(full);
        if (selectButton) selectButton.interactable = !full;
    }
}
