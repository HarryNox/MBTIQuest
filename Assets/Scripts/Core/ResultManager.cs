using UnityEngine;
using TMPro;

public class ResultManager : MonoBehaviour
{
    public static ResultManager Instance;

    [Header("UI Elements")]
    public GameObject resultPanel;
    public TextMeshProUGUI resultTitleText;       // 「GAME CLEAR!!」等の見出し
    public TextMeshProUGUI resultDescriptionText; // その下の説明文

    private void Awake()
    {
        Instance = this;
        // 最初はリザルト画面を隠しておく
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    // ゲームクリア時に呼ばれる
    public void ShowGameClear()
    {
        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultTitleText != null) resultTitleText.text = "GAME CLEAR!!";
        if (resultDescriptionText != null) 
        {
            resultDescriptionText.text = "見事魔王を討伐し、世界に平和が戻った！\n\nMBTIの力を結集した勇者たちの勝利だ！";
        }
    }

    // 全滅時に呼ばれる
    public void ShowGameOver()
    {
        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultTitleText != null) resultTitleText.text = "GAME OVER...";
        if (resultDescriptionText != null) 
        {
            resultDescriptionText.text = "勇者たちは力尽きてしまった...\n\n世界は闇に包まれた...";
        }
    }

    // UIの「タイトルへ戻る」ボタンから呼ぶためのメソッド
    public void ReturnToTitle()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScene");
    }
}
