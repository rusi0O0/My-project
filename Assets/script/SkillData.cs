using UnityEngine;

public enum SkillSelectType
{
    Unit,   // キャラクターを選択
    Area    // マスを選択
}
public enum SkillTarget
{
    Enemy,
    Ally,
    Both
}

public enum SkillEffect
{
    Damage,
    Heal
}

[CreateAssetMenu(fileName = "NewSkill", menuName = "Game/Skill Data")]
public class SkillData : ScriptableObject
{
    [Header("基本情報")]
    public string skillName;

    [TextArea(2, 4)]
    public string description;

    [Header("スキル設定")]
    public SkillTarget targetType;
    public SkillEffect effectType;

    [Header("効果量・範囲")]
    public int power = 20;
    public int range = 1;

    [Header("使用回数")]
    public int maxUses = 3;
    [Header("対象選択方法")]
    public SkillSelectType selectType;
}