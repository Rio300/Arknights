using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "BWN/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("기본 정보")]
    public int    index;
    public string no;
    public string enemyName;
    public string role;
    [TextArea] public string desc;
    public Sprite portrait;
    public Sprite enragedPortrait;

    [Header("전투 스탯")]
    public int str;
    public int intelligence;
    public int defense;
    public int resistance;
    public int vitality;
    public int range;
    public int speed;
    public int skill0 = -1;

    [Header("라인 디펜스 전용")]
    public bool isLDEnemy = false;
}
