using UnityEngine;

[CreateAssetMenu(fileName = "New Agent", menuName = "BWN/Agent Data")]
public class AgentData : ScriptableObject
{
    [Header("기본 정보")]
    public int    index;
    public string no;
    public string agentName;
    public string hanja;
    public string role;
    [TextArea] public string desc;
    public Sprite portrait;
    public string squad;

    [Header("전투 스탯")]
    public int str;
    public int intelligence;
    public int defense;
    public int resistance;
    public int vitality;
    public int range;
    public int speed;

    [Header("스킬")]
    public int skill0;
    public int skill0Cd;
    public int skill1;
    public int skill1Cd;
    public int skillUlt;
    public int basicHits = 1;

    [Header("심연 감응 패시브")]
    public SyncPassiveData syncPassive = new SyncPassiveData();

    [Header("사용 가능 모드")]
    public bool modeStory       = true;
    public bool modeBattle      = true;
    public bool modeLineDefense = true;
}
