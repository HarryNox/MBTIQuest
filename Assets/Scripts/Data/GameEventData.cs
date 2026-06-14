using UnityEngine;
using System.Collections.Generic;

public enum EventType
{
    DialogueOnly,
    Battle,
    StatChange,
    ItemDrop // If you want to add items later
}

[CreateAssetMenu(fileName = "NewGameEvent", menuName = "MbtiQuest/GameEvent")]
public class GameEventData : ScriptableObject
{
    public string eventName;
    [TextArea(3, 10)]
    public string eventText;
    
    public EventType eventType;
    
    [Header("If Stat Change (Buff/Debuff/Damage)")]
    public int hpChange;
    public List<StatusEffectData> appliedStatuses; // Statuses to apply to party
    
    [Header("If Battle")]
    public EnemyData enemyToFight;
    
    [Header("Conditions (Optional)")]
    public MbtiCharacterData requiredCharacter; // Event only happens if this character is in party
}
