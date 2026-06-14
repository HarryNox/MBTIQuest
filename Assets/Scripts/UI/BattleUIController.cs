using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class BattleUIController : MonoBehaviour
{
    [Header("Player UI")]
    public TextMeshProUGUI playerHPText;
    public Slider playerHPSlider;

    [Header("Enemy UI")]
    public TextMeshProUGUI enemyNameText;
    public Slider enemyHPSlider;

    [Header("Action Buttons")]
    public Button attackButton;
    public Button skillButton;
    public Button defenseButton;

    [Header("System")]
    public TextMeshProUGUI battleLogText;

    private BattleCharacter currentHero;

    public void InitializeBattleUI(BattleCharacter hero, EnemyData enemy)
    {
        currentHero = hero;
        
        // Enemy Setup
        enemyNameText.text = enemy.enemyName;
        enemyHPSlider.maxValue = enemy.maxHP;
        enemyHPSlider.value = enemy.maxHP;

        // Player Setup
        UpdatePlayerHP();

        // Button Setup
        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => OnAttackButtonClicked());

        defenseButton.onClick.RemoveAllListeners();
        defenseButton.onClick.AddListener(() => OnDefenseButtonClicked());
        
        LogMessage($"{enemy.enemyName} があらわれた！");
    }

    public void UpdateEnemyHP(int currentHP)
    {
        enemyHPSlider.value = currentHP;
    }

    public void UpdatePlayerHP()
    {
        if (currentHero != null)
        {
            playerHPSlider.maxValue = currentHero.maxHP;
            playerHPSlider.value = currentHero.currentHP;
            playerHPText.text = $"HP: {currentHero.currentHP} / {currentHero.maxHP}";
        }
    }

    public void LogMessage(string message)
    {
        battleLogText.text = message;
    }

    private void OnAttackButtonClicked()
    {
        // 攻撃処理の呼び出し（後でBattleManagerと連携）
        Debug.Log("攻撃ボタンが押された！");
    }

    private void OnDefenseButtonClicked()
    {
        // 防御処理の呼び出し
        Debug.Log("防御ボタンが押された！");
    }
}
