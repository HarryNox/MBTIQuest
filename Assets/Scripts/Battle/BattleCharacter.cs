using UnityEngine;
using System.Collections.Generic;

// Holds runtime data for a character during battle/events
[System.Serializable]
public class BattleCharacter
{
    public MbtiCharacterData baseData;
    
    public int currentHP;
    public int maxHP;
    public int currentAttack;
    public int currentMagic;
    public int currentDefense;
    
    public List<StatusEffectData> activeStatuses = new List<StatusEffectData>();

    public BattleCharacter(MbtiCharacterData data)
    {
        baseData = data;
        maxHP = data.baseHP > 0 ? data.baseHP : 50; // HP未設定なら50にする
        currentHP = maxHP;
        currentAttack = data.baseAttack > 0 ? data.baseAttack : 10;
        currentMagic = data.baseMagic > 0 ? data.baseMagic : 10;
        currentDefense = data.baseDefense;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;
    }

    public void Heal(int amount)
    {
        currentHP += amount;
        if (currentHP > maxHP) currentHP = maxHP;
    }

    public void ApplyStatus(StatusEffectData status)
    {
        activeStatuses.Add(status);
        // Apply immediate stat changes if any
        currentAttack += status.attackModifier;
        currentDefense += status.defenseModifier;
    }

    public void RemoveStatus(StatusEffectData status)
    {
        if (activeStatuses.Contains(status))
        {
            activeStatuses.Remove(status);
            // Revert stat changes
            currentAttack -= status.attackModifier;
            currentDefense -= status.defenseModifier;
        }
    }
}
