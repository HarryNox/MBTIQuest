using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    [Header("Event UI Panels")]
    public GameObject eventPanel;
    public TextMeshProUGUI eventTitleText;
    public TextMeshProUGUI eventDescriptionText;
    public Button nextButton;

    private GameEventData currentEvent;

    private System.Collections.Generic.Queue<GameEventData> eventQueue = new System.Collections.Generic.Queue<GameEventData>();

    private void Awake()
    {
        Instance = this;
    }

    // 複数のイベントをキューに積んで順番に再生する
    public void QueueEvents(System.Collections.Generic.List<GameEventData> events)
    {
        foreach (var ev in events)
        {
            eventQueue.Enqueue(ev);
        }
        ShowNextEvent();
    }

    public void StartEvent(GameEventData gameEvent)
    {
        eventQueue.Clear();
        eventQueue.Enqueue(gameEvent);
        ShowNextEvent();
    }

    private void ShowNextEvent()
    {
        if (eventQueue.Count > 0)
        {
            currentEvent = eventQueue.Dequeue();
            if (eventPanel != null) eventPanel.SetActive(true);
            
            if (eventTitleText != null) eventTitleText.text = currentEvent.eventName;
            if (eventDescriptionText != null) eventDescriptionText.text = currentEvent.eventText;

            if (nextButton != null)
            {
                nextButton.onClick.RemoveAllListeners();
                nextButton.onClick.AddListener(OnNextButtonClicked);
            }
        }
        else
        {
            if (eventPanel != null) eventPanel.SetActive(false);
            if (JourneyManager.Instance != null) JourneyManager.Instance.StartNextStage();
        }
    }

    private void OnNextButtonClicked()
    {
        // イベントの種類に応じてステータス変化やバトルを処理
        switch (currentEvent.eventType)
        {
            case EventType.DialogueOnly:
                Debug.Log("会話イベント終了。");
                ShowNextEvent();
                break;
            
            case EventType.StatChange:
                ApplyStatChange(currentEvent);
                ShowNextEvent();
                break;

            case EventType.Battle:
                Debug.Log($"バトル開始: {currentEvent.enemyToFight.enemyName}");
                if (eventPanel != null) eventPanel.SetActive(false);
                if (BattleManager.Instance != null)
                {
                    BattleManager.Instance.StartBattle(currentEvent.enemyToFight);
                }
                break;
        }
    }

    private void ApplyStatChange(GameEventData ev)
    {
        if (GameManager.Instance != null && GameManager.Instance.runtimeParty.Count > 0)
        {
            foreach (var character in GameManager.Instance.runtimeParty)
            {
                if (ev.hpChange < 0)
                {
                    character.TakeDamage(-ev.hpChange);
                }
                else if (ev.hpChange > 0)
                {
                    character.Heal(ev.hpChange);
                }

                if (ev.appliedStatuses != null)
                {
                    foreach (var status in ev.appliedStatuses)
                    {
                        character.ApplyStatus(status);
                    }
                }
            }
            Debug.Log($"パーティ全体のHPが {ev.hpChange} 変動しました！");
        }
    }
}
