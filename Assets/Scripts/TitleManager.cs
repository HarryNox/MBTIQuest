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

    [Header("Character Selection UI")]
    public GameObject departButtonObj;
    public TextMeshProUGUI mbtiDescriptionText;
    public Image mbtiPreviewImage;
    
    [Header("Character Slots (0=Hero, 1-3=Companions)")]
    public UnityEngine.UI.Image[] partySlotImages = new UnityEngine.UI.Image[4];
    private int currentSlotIndex = 0;

    [Header("Available MBTI Characters")]
    public System.Collections.Generic.List<MbtiCharacterData> availableCharacters;
    
    private MbtiCharacterData[] currentSelectedParty = new MbtiCharacterData[4];

    // 最初に呼ばれる
    void Start()
    {
        if (departButtonObj != null) departButtonObj.SetActive(false);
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
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (charSelectPanel != null) charSelectPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (compatibilityPanel != null) compatibilityPanel.SetActive(false);
    }

    // --- キャラ選択ロジック ---

    // 4つの枠（勇者、おとも1〜3）のどれを選ぶか決める
    public void OnPartySlotClicked(int slotIndex)
    {
        currentSlotIndex = slotIndex;
        Debug.Log($"枠 {slotIndex} を選択中...");
    }

    // 左に並んだMBTIのボタンを押した時
    public void OnMbtiTypeClicked(int characterIndex)
    {
        if (characterIndex < 0 || characterIndex >= availableCharacters.Count) return;

        MbtiCharacterData charData = availableCharacters[characterIndex];
        currentSelectedParty[currentSlotIndex] = charData;

        // UIの更新
        if (mbtiDescriptionText != null) mbtiDescriptionText.text = charData.description;
        if (mbtiPreviewImage != null) mbtiPreviewImage.sprite = charData.characterSprite;
        
        if (partySlotImages.Length > currentSlotIndex && partySlotImages[currentSlotIndex] != null)
        {
            partySlotImages[currentSlotIndex].sprite = charData.characterSprite;
            // 透明度を1（不透明）にする
            var color = partySlotImages[currentSlotIndex].color;
            color.a = 1f;
            partySlotImages[currentSlotIndex].color = color;
        }

        CheckAllSelected();

        // 次の空きスロットへ自動移動
        for (int i = 0; i < 4; i++)
        {
            if (currentSelectedParty[i] == null)
            {
                currentSlotIndex = i;
                break;
            }
        }
    }

    private void CheckAllSelected()
    {
        bool allSelected = true;
        foreach (var c in currentSelectedParty)
        {
            if (c == null) allSelected = false;
        }

        if (departButtonObj != null)
        {
            departButtonObj.SetActive(allSelected);
        }
    }

    // --- ボタンアクション ---

    public void OnDepartClicked()
    {
        // GameManagerに選んだパーティーを渡す
        if (GameManager.Instance != null)
        {
            GameManager.Instance.selectedParty.Clear();
            foreach (var c in currentSelectedParty)
            {
                GameManager.Instance.selectedParty.Add(c);
            }
        }

        // 次のゲームシーン（GameScene）へ移動
        SceneManager.LoadScene("GameScene");
    }

    public void OnGearIconClicked()
    {
        Debug.Log("設定画面（歯車）が開かれました");
        // ここに設定用のパネル表示などを追加可能
    }
}