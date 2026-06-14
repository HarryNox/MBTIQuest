using UnityEngine;
using System.Collections.Generic;

public class JourneyManager : MonoBehaviour
{
    public static JourneyManager Instance;

    [Header("Journey Settings")]
    public int currentStage = 1;

    [Header("1. バトルイベント（固定）")]
    public List<GameEventData> fixedBattles; // ステージ1, 3, 5で戦う固定の敵イベント

    [Header("2. 道中イベント（ランダム）")]
    public List<GameEventData> randomEvents; // ステージ2, 4で起きるランダムイベント

    private void Awake()
    {
        Instance = this;
    }

    public void StartNextStage()
    {
        if (currentStage > 5)
        {
            Debug.Log("GAME CLEAR!! 全てのステージをクリアした！");
            if (ResultManager.Instance != null)
            {
                ResultManager.Instance.ShowGameClear();
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScene");
            }
            return;
        }

        GameEventData nextEvent = null;

        // ステージ1, 3, 5 は「固定バトル」
        if (currentStage == 1 || currentStage == 3 || currentStage == 5)
        {
            int battleIndex = (currentStage - 1) / 2; // 0, 1, 2番目のバトルを取得
            if (battleIndex < fixedBattles.Count)
            {
                nextEvent = fixedBattles[battleIndex];
            }
        }
        // ステージ2, 4 は「ランダムな道中イベント」
        else if (currentStage == 2 || currentStage == 4)
        {
            // Event Stage
            Debug.Log($"ステージ {currentStage}： 道中イベント発生！");
            
            var affinityEvents = EventGenerator.GeneratePartyEvents();
            if (affinityEvents.Count > 0)
            {
                if (EventManager.Instance != null) EventManager.Instance.QueueEvents(affinityEvents);
                currentStage++;
                return;
            }
            else
            {
                // パーティがいない場合のフォールバック
                if (randomEvents != null && randomEvents.Count > 0)
                {
                    int rand = Random.Range(0, randomEvents.Count);
                    if (EventManager.Instance != null) EventManager.Instance.StartEvent(randomEvents[rand]);
                    currentStage++;
                    return;
                }
                else
                {
                    currentStage++;
                    StartNextStage();
                    return;
                }
            }
        }

        if (nextEvent != null)
        {
            Debug.Log($"ステージ {currentStage} 開始！");
            EventManager.Instance.StartEvent(nextEvent);
            currentStage++;
        }
        else
        {
            Debug.LogWarning($"ステージ {currentStage} のデータがセットされていません！");
            currentStage++;
            StartNextStage(); // データが無ければスキップして次へ
        }
    }
}
