using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;

    public EnemyData currentEnemy;
    public int enemyCurrentHP;

    [Header("UI Elements")]
    public GameObject battleUI;
    public TMPro.TextMeshProUGUI enemyNameText;
    public TMPro.TextMeshProUGUI enemyHpText;
    public TMPro.TextMeshProUGUI battleLogText;
    public UnityEngine.UI.Slider enemyHpSlider;

    [Header("Party UI (Max 4)")]
    public GameObject[] partyMemberUIGroups;
    public UnityEngine.UI.Image[] partyImages;
    public TMPro.TextMeshProUGUI[] partyMbtiTexts;
    public TMPro.TextMeshProUGUI[] partyHpTexts;
    public UnityEngine.UI.Slider[] partyHpSliders;

    [Header("Debug")]
    public EnemyData testEnemy; // テスト用敵データ
    
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // GameManagerのデータがない（直接GameSceneを再生した）場合のテスト用
        if (GameManager.Instance != null && GameManager.Instance.runtimeParty.Count == 0)
        {
            GameManager.Instance.InitializeRuntimeParty();
        }
    }

    public void StartBattle(EnemyData enemy)
    {
        currentEnemy = enemy;
        enemyCurrentHP = enemy.maxHP;
        
        battleUI.SetActive(true);
        UpdateUI();
        LogMessage($"{enemy.enemyName} があらわれた！");
        
        // Start Turn-based loop
        StartCoroutine(BattleRoutine());
    }

    private IEnumerator BattleRoutine()
    {
        while (enemyCurrentHP > 0 && IsPartyAlive())
        {
            var hero = GameManager.Instance.runtimeParty[0];
            
            // 1. 勇者のターン（生きている場合のみコマンド選択）
            if (hero.currentHP > 0)
            {
                LogMessage("勇者のターン！ どうする？");
                yield return new WaitUntil(() => playerActionSelected);
                
                if (TryBattleAffinityEvent(hero))
                {
                    UpdateUI();
                    yield return new WaitForSeconds(1.5f);
                }
                else
                {
                    ExecuteHeroAction(hero);
                    UpdateUI();
                }
                playerActionSelected = false;
            }

            if (enemyCurrentHP <= 0) break;

            // 2. おともの自動ターン
            for (int i = 1; i < GameManager.Instance.runtimeParty.Count; i++)
            {
                var companion = GameManager.Instance.runtimeParty[i];
                if (companion.currentHP > 0)
                {
                    yield return new WaitForSeconds(1f);
                    
                    if (TryBattleAffinityEvent(companion))
                    {
                        UpdateUI();
                    }
                    else
                    {
                        string name = companion.baseData != null ? companion.baseData.typeName : $"おとも{i}";
                        LogMessage($"{name} の自動攻撃！");
                        enemyCurrentHP -= companion.currentAttack;
                        UpdateUI();
                    }
                    
                    if (enemyCurrentHP <= 0) break;
                }
            }

            if (enemyCurrentHP <= 0) break;

            yield return new WaitForSeconds(1.5f);

            // 3. 敵のターン（生きている味方からランダムに攻撃）
            EnemyAttack();
            UpdateUI();

            yield return new WaitForSeconds(1f);

            // 4. ステータス異常処理
            ProcessStatusEffects();
        }

        if (enemyCurrentHP <= 0)
        {
            LogMessage($"{currentEnemy.enemyName} をたおした！");
            yield return new WaitForSeconds(2f);
            battleUI.SetActive(false);
            if (ResultManager.Instance != null && JourneyManager.Instance != null && JourneyManager.Instance.currentStage >= 5)
            {
                ResultManager.Instance.ShowGameClear(); // ボスを倒したらクリア
            }
            else if (JourneyManager.Instance != null) 
            {
                JourneyManager.Instance.StartNextStage();
            }
        }
        else
        {
            LogMessage("勇者たちは全滅してしまった...");
            yield return new WaitForSeconds(2f);
            battleUI.SetActive(false);
            
            if (ResultManager.Instance != null)
            {
                ResultManager.Instance.ShowGameOver();
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScene");
            }
        }
    }

    private bool playerActionSelected = false;
    private int playerActionType = 0; // 0:Attack, 1:Skill, 2:Defend

    // 攻撃ボタン用
    public void OnAttackButton()
    {
        playerActionType = 0;
        playerActionSelected = true;
    }

    // 特技ボタン用
    public void OnSkillButton()
    {
        playerActionType = 1;
        playerActionSelected = true;
    }

    // 防御ボタン用
    public void OnDefenseButton()
    {
        playerActionType = 2;
        playerActionSelected = true;
    }

    private bool TryBattleAffinityEvent(BattleCharacter actor)
    {
        if (GameManager.Instance == null || GameManager.Instance.runtimeParty.Count < 2) return false;
        
        var party = GameManager.Instance.runtimeParty;
        var aliveMembers = new System.Collections.Generic.List<BattleCharacter>();
        foreach (var p in party) if (p.currentHP > 0 && p != actor) aliveMembers.Add(p);
        
        if (aliveMembers.Count == 0) return false;
        
        var goodTargets = new System.Collections.Generic.List<BattleCharacter>();
        var badTargets = new System.Collections.Generic.List<BattleCharacter>();
        
        foreach (var target in aliveMembers)
        {
            if (actor.baseData == null || target.baseData == null) continue;
            var aff = MbtiAffinityManager.GetAffinity(actor.baseData.typeName, target.baseData.typeName);
            if (aff == AffinityLevel.Good) goodTargets.Add(target);
            else if (aff == AffinityLevel.Bad) badTargets.Add(target);
        }
        
        // 相性✗（60%で喧嘩して攻撃）
        if (badTargets.Count > 0 && Random.value < 0.60f)
        {
            var target = badTargets[Random.Range(0, badTargets.Count)];
            int dmg = 15;
            target.TakeDamage(dmg);
            LogMessage($"{actor.baseData.typeName} は {target.baseData.typeName} と仲が悪く、喧嘩を始めてしまった！\n{target.baseData.typeName} に {dmg} のダメージ！");
            return true;
        }
        
        // 相性◎（20%でかばう/回復）
        if (goodTargets.Count > 0 && Random.value < 0.20f)
        {
            var target = goodTargets[Random.Range(0, goodTargets.Count)];
            int heal = 25;
            target.Heal(heal);
            LogMessage($"{actor.baseData.typeName} は相性バツグンの {target.baseData.typeName} を助けた！\n{target.baseData.typeName} のHPが {heal} 回復！");
            return true;
        }
        
        return false;
    }

    private void ExecuteHeroAction(BattleCharacter hero)
    {
        if (playerActionType == 1) // 特技
        {
            LogMessage("勇者の特技！");
            enemyCurrentHP -= (hero.currentMagic + 15); // 特技は魔法力依存
        }
        else if (playerActionType == 2) // 防御
        {
            LogMessage("勇者は身を丸めて防御している！");
            hero.currentHP = Mathf.Min(hero.currentHP + 20, hero.maxHP);
        }
        else // 攻撃
        {
            LogMessage("勇者の攻撃！");
            enemyCurrentHP -= hero.currentAttack;
        }
        if (Random.value < 0.3f)
        {
            LogMessage("ランダム相性イベント！ ステータスが変化した！");
        }
    }

    private void EnemyAttack()
    {
        // 生きている味方をリストアップ
        var aliveMembers = new System.Collections.Generic.List<BattleCharacter>();
        foreach (var p in GameManager.Instance.runtimeParty)
        {
            if (p.currentHP > 0) aliveMembers.Add(p);
        }

        if (aliveMembers.Count > 0)
        {
            // ランダムに誰かを攻撃
            var target = aliveMembers[Random.Range(0, aliveMembers.Count)];
            int damage = Mathf.Max(0, currentEnemy.attack - target.currentDefense);
            target.TakeDamage(damage);
            
            string targetName = (target == GameManager.Instance.runtimeParty[0]) ? "勇者" : target.baseData.typeName;
            LogMessage($"{currentEnemy.enemyName} の攻撃！ {targetName} は {damage} のダメージを受けた！");
        }
    }

    private bool IsPartyAlive()
    {
        // パーティ全員で全滅判定
        foreach (var p in GameManager.Instance.runtimeParty)
        {
            if (p.currentHP > 0) return true;
        }
        return false;
    }

    private void ProcessStatusEffects()
    {
        // ループして各キャラのステータス異常（毒など）を処理する
    }

    private void UpdateUI()
    {
        if (enemyNameText != null && currentEnemy != null) enemyNameText.text = currentEnemy.enemyName;
        if (enemyHpText != null) enemyHpText.text = $"HP: {enemyCurrentHP}/{currentEnemy.maxHP}";
        if (enemyHpSlider != null && currentEnemy != null) 
        {
            enemyHpSlider.maxValue = currentEnemy.maxHP;
            enemyHpSlider.value = enemyCurrentHP;
        }
        
        if (GameManager.Instance != null && GameManager.Instance.runtimeParty.Count > 0)
        {
            for (int i = 0; i < 4; i++)
            {
                if (i < GameManager.Instance.runtimeParty.Count)
                {
                    var p = GameManager.Instance.runtimeParty[i];
                    if (partyMemberUIGroups != null && partyMemberUIGroups.Length > i && partyMemberUIGroups[i] != null)
                        partyMemberUIGroups[i].SetActive(true);

                    if (partyMbtiTexts != null && partyMbtiTexts.Length > i && partyMbtiTexts[i] != null)
                        partyMbtiTexts[i].text = p.baseData != null ? p.baseData.typeName : "Unknown";

                    if (partyHpTexts != null && partyHpTexts.Length > i && partyHpTexts[i] != null)
                        partyHpTexts[i].text = $"HP: {p.currentHP}/{p.maxHP}";
                        
                    if (partyHpSliders != null && partyHpSliders.Length > i && partyHpSliders[i] != null)
                    {
                        partyHpSliders[i].maxValue = p.maxHP;
                        partyHpSliders[i].value = p.currentHP;
                    }
                }
                else
                {
                    if (partyMemberUIGroups != null && partyMemberUIGroups.Length > i && partyMemberUIGroups[i] != null)
                        partyMemberUIGroups[i].SetActive(false);
                }
            }
        }
    }

    private void LogMessage(string msg)
    {
        Debug.Log(msg);
        if (battleLogText != null) battleLogText.text = msg;
    }
}
