using UnityEngine;

[CreateAssetMenu(fileName = "NewStatusEffect", menuName = "MbtiQuest/StatusEffect")]
public class StatusEffectData : ScriptableObject
{
    public string effectName;
    [TextArea]
    public string description;
    
    [Header("Effect Modifiers")]
    public int hpChangePerTurn;
    public int attackModifier;
    public int defenseModifier;
    
    [Header("Duration")]
    public int durationTurns = 3; // 0 means infinite until removed
    
    [Header("Visuals")]
    public GameObject effectParticles; // Optional visual effect
    public Sprite effectIcon;
}
