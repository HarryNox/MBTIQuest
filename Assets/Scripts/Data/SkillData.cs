using UnityEngine;

public enum SkillType
{
    Attack,
    Heal,
    Buff,
    Debuff
}

[CreateAssetMenu(fileName = "NewSkill", menuName = "MbtiQuest/SkillData")]
public class SkillData : ScriptableObject
{
    public string skillName;
    [TextArea]
    public string description;
    
    public SkillType skillType;
    public int power; // Damage or Heal amount
    
    [Header("Status Effects")]
    public StatusEffectData statusEffect; // Effect to apply (Buff to self/ally, Debuff to enemy)
    
    [Header("Visuals")]
    public GameObject skillEffectPrefab;
}
