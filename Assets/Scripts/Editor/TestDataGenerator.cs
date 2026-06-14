using UnityEngine;
using UnityEditor;
using System.IO;

public class TestDataGenerator
{
    [MenuItem("MbtiQuest/Generate Test Data")]
    public static void GenerateData()
    {
        string dataPath = "Assets/Data/Test";
        if (!AssetDatabase.IsValidFolder("Assets/Data")) AssetDatabase.CreateFolder("Assets", "Data");
        if (!AssetDatabase.IsValidFolder(dataPath)) AssetDatabase.CreateFolder("Assets/Data", "Test");

        // 1. Status Effects
        StatusEffectData poison = ScriptableObject.CreateInstance<StatusEffectData>();
        poison.effectName = "毒";
        poison.description = "毎ターンHPが減る";
        poison.hpChangePerTurn = -5;
        poison.durationTurns = 3;
        AssetDatabase.CreateAsset(poison, $"{dataPath}/Status_Poison.asset");

        StatusEffectData attackBuff = ScriptableObject.CreateInstance<StatusEffectData>();
        attackBuff.effectName = "攻撃力アップ";
        attackBuff.description = "攻撃力が上がる";
        attackBuff.attackModifier = 10;
        attackBuff.durationTurns = 3;
        AssetDatabase.CreateAsset(attackBuff, $"{dataPath}/Status_AtkUp.asset");

        // 2. Skills
        SkillData fireMagic = ScriptableObject.CreateInstance<SkillData>();
        fireMagic.skillName = "ファイア";
        fireMagic.description = "敵に炎ダメージ";
        fireMagic.skillType = SkillType.Attack;
        fireMagic.power = 20;
        AssetDatabase.CreateAsset(fireMagic, $"{dataPath}/Skill_Fire.asset");

        SkillData healMagic = ScriptableObject.CreateInstance<SkillData>();
        healMagic.skillName = "ヒール";
        healMagic.description = "味方のHPを回復";
        healMagic.skillType = SkillType.Heal;
        healMagic.power = 30;
        AssetDatabase.CreateAsset(healMagic, $"{dataPath}/Skill_Heal.asset");

        // 3. Enemies
        EnemyData slime = ScriptableObject.CreateInstance<EnemyData>();
        slime.enemyName = "スライム";
        slime.maxHP = 50;
        slime.attack = 10;
        slime.defense = 5;
        slime.isBoss = false;
        AssetDatabase.CreateAsset(slime, $"{dataPath}/Enemy_Slime.asset");

        EnemyData boss = ScriptableObject.CreateInstance<EnemyData>();
        boss.enemyName = "魔王";
        boss.maxHP = 300;
        boss.attack = 30;
        boss.defense = 15;
        boss.isBoss = true;
        AssetDatabase.CreateAsset(boss, $"{dataPath}/Enemy_DemonKing.asset");

        // 4. Game Events (Random)
        GameEventData trapEvent = ScriptableObject.CreateInstance<GameEventData>();
        trapEvent.eventName = "落とし穴";
        trapEvent.eventText = "道に隠された落とし穴に落ちてしまった！\n全員が10ダメージを受けた！";
        trapEvent.eventType = EventType.StatChange;
        trapEvent.hpChange = -10;
        AssetDatabase.CreateAsset(trapEvent, $"{dataPath}/R_falltrap.asset");

        // 5. Game Events (Battle Fixed)
        GameEventData battleEvent = ScriptableObject.CreateInstance<GameEventData>();
        battleEvent.eventName = "スライムとの遭遇";
        battleEvent.eventText = "野生のスライムが飛び出してきた！";
        battleEvent.eventType = EventType.Battle;
        battleEvent.enemyToFight = slime;
        AssetDatabase.CreateAsset(battleEvent, $"{dataPath}/B_slime.asset");

        GameEventData bossEvent = ScriptableObject.CreateInstance<GameEventData>();
        bossEvent.eventName = "魔王の降臨";
        bossEvent.eventText = "ついに魔王が姿を現した...！\n世界を救うための最終決戦だ！";
        bossEvent.eventType = EventType.Battle;
        bossEvent.enemyToFight = boss;
        AssetDatabase.CreateAsset(bossEvent, $"{dataPath}/B_boss.asset");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("テストデータの生成が完了しました！ Assets/Data/Test フォルダを確認してください。");
    }
}
