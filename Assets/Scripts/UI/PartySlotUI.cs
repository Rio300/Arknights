using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartySlotUI : MonoBehaviour
{
    public Image portrait;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI rowLabel;
    public Button removeButton;
    public GameObject emptyIndicator;

    private PartyEntry _entry;
    private System.Action<PartyEntry> _onRemove;

    public void Set(PartyEntry entry, string rowLabelStr, System.Action<PartyEntry> onRemove)
    {
        _entry = entry;
        _onRemove = onRemove;

        bool hasEntry = entry != null;
        if (emptyIndicator) emptyIndicator.SetActive(!hasEntry);
        if (portrait) portrait.gameObject.SetActive(hasEntry);
        if (nameText) nameText.gameObject.SetActive(hasEntry);
        if (removeButton) removeButton.gameObject.SetActive(hasEntry);

        if (hasEntry)
        {
            if (nameText && entry.data) nameText.text = entry.data.agentName;
            if (rowLabel) rowLabel.text = rowLabelStr;
            if (portrait && entry.data?.portrait) portrait.sprite = entry.data.portrait;

            removeButton?.onClick.RemoveAllListeners();
            removeButton?.onClick.AddListener(() => _onRemove?.Invoke(_entry));
        }
    }
}
