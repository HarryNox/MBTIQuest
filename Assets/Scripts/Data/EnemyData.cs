using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "MbtiQuest/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int maxHP;
    public int attack;
    public int defense;
    public Sprite enemySprite;
    
    [Header("Boss Settings")]
    public bool isBoss;
}
