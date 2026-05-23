using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyCard : MonoBehaviour
{
    public Image              portrait;
    public Slider             hpBar;
    public TextMeshProUGUI    nameText;
    public TextMeshProUGUI    distanceText;

    private EnemyRuntime _unit;

    public void Init(EnemyRuntime unit)
    {
        _unit = unit;
        if (nameText)     nameText.text     = unit.enemyName;
        if (portrait && unit.data.portrait) portrait.sprite = unit.data.portrait;
        Refresh();
    }

    public void Refresh()
    {
        if (_unit == null) return;
        if (hpBar)       hpBar.value       = _unit.HpRatio;
        if (distanceText) distanceText.text = $"거리 {_unit.distance}";
    }
}
