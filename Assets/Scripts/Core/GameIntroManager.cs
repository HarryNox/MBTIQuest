using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameIntroManager : MonoBehaviour
{
    [Header("Depart Panel UI")]
    public GameObject departPanel;
    public Image[] characterImages = new Image[4];
    public TextMeshProUGUI[] characterNames = new TextMeshProUGUI[4];

    private void Start()
    {
        // 1. 他のパネル（バトルやイベント）が被らないように最初に確実に隠す
        if (EventManager.Instance != null && EventManager.Instance.eventPanel != null)
            EventManager.Instance.eventPanel.SetActive(false);
            
        if (BattleManager.Instance != null && BattleManager.Instance.battleUI != null)
            BattleManager.Instance.battleUI.SetActive(false);

        // 2. 出発演出を開始
        StartCoroutine(ShowIntroRoutine());
    }

    private IEnumerator ShowIntroRoutine()
    {
        // パーティメンバーの戦闘用データ（HPなど）をここで初期化する
        if (GameManager.Instance != null)
        {
            GameManager.Instance.InitializeRuntimeParty();
        }

        // 出発画面を表示
        departPanel.SetActive(true);

        // GameManagerから選ばれた4人のキャラ情報を取得してUIに表示
        if (GameManager.Instance != null && GameManager.Instance.selectedParty != null)
        {
            // まずは枠をすべてオフにしておく
            for(int i = 0; i < 4; i++) 
            {
                if(characterImages[i] != null) characterImages[i].gameObject.SetActive(false);
                if(characterNames[i] != null) characterNames[i].gameObject.SetActive(false);
            }

            // 選ばれたキャラクターの画像と名前をセットして表示
            for (int i = 0; i < GameManager.Instance.selectedParty.Count; i++)
            {
                if (i >= 4) break;
                
                var charData = GameManager.Instance.selectedParty[i];
                if (charData != null)
                {
                    if(characterImages[i] != null)
                    {
                        characterImages[i].sprite = charData.characterSprite;
                        characterImages[i].gameObject.SetActive(true);
                    }
                    if(characterNames[i] != null)
                    {
                        characterNames[i].text = charData.typeName;
                        characterNames[i].gameObject.SetActive(true);
                    }
                }
            }
        }

        // 3秒間この画面を表示したまま待つ
        yield return new WaitForSeconds(3f);

        // 出発画面を閉じる
        departPanel.SetActive(false);

        // JourneyManagerを使って最初の道中イベントを開始！
        Debug.Log("冒険開始！最初のイベントへ移行します。");
        if (JourneyManager.Instance != null)
        {
            JourneyManager.Instance.StartNextStage();
        }
    }
}
