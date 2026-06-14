using UnityEngine;

[CreateAssetMenu(fileName = "NewMbtiData", menuName = "MbtiQuest/MbtiCharacterData")]
public class MbtiCharacterData : ScriptableObject
{
    public string typeName;
    public string jobTitle;
    [TextArea(3, 5)]
    public string description;
    public string hiddenRole;
    public int baseHP;
    public int baseAttack;
    public int baseMagic;
    public int baseDefense;
    public Sprite characterSprite;
    
    [Header("Skills")]
    public System.Collections.Generic.List<SkillData> skills;
}