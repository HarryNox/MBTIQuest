using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TitleManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject charSelectPanel;
    public GameObject creditsPanel;
    public GameObject compatibilityPanel;

    [Header("Character Selection")]
    public TextMeshProUGUI mbtiDescriptionText;
    public Image mbtiPreviewImage;
    public Button departButton;

    // 最初に呼ばれる
    void Start()
    {
        ShowMainMenu();
    }

    // --- 画面切り替えメソッド ---

    public void ShowMainMenu()
    {
        HideAllPanels();
        mainMenuPanel.SetActive(true);
    }

    public void ShowCharSelect()
    {
        HideAllPanels();
        charSelectPanel.SetActive(true);
    }

    public void ShowCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void ShowCompatibility()
    {
        compatibilityPanel.SetActive(true);
    }

    public void HidePanel(GameObject panel)
    {
        panel.SetActive(false);
    }

    private void HideAllPanels()
    {
        mainMenuPanel.SetActive(false);
        charSelectPanel.SetActive(false);
        creditsPanel.SetActive(false);
        compatibilityPanel.SetActive(false);
    }

    // --- ボタンアクション ---

    public void OnDepartClicked()
    {
        // 次のゲームシーン（GameScene）へ移動
        SceneManager.LoadScene("GameScene");
    }

    public void OnGearIconClicked()
    {
        Debug.Log("設定画面（歯車）が開かれました");
        // ここに設定用のパネル表示などを追加可能
    }
}