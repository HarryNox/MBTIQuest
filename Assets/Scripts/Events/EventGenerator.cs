using UnityEngine;
using System.Collections.Generic;

public static class EventGenerator
{
    public static List<GameEventData> GeneratePartyEvents()
    {
        List<GameEventData> eventsToRun = new List<GameEventData>();
        
        if (GameManager.Instance == null || GameManager.Instance.runtimeParty.Count < 2)
            return eventsToRun; // Not enough members for pair events
            
        var party = GameManager.Instance.runtimeParty;
        
        // Find all pairs
        List<(BattleCharacter, BattleCharacter, AffinityLevel)> pairs = new List<(BattleCharacter, BattleCharacter, AffinityLevel)>();
        
        for (int i = 0; i < party.Count; i++)
        {
            for (int j = i + 1; j < party.Count; j++)
            {
                string mbti1 = party[i].baseData.typeName;
                string mbti2 = party[j].baseData.typeName;
                AffinityLevel affinity = MbtiAffinityManager.GetAffinity(mbti1, mbti2);
                pairs.Add((party[i], party[j], affinity));
            }
        }
        
        // Filter good/bad pairs
        var interestingPairs = pairs.FindAll(p => p.Item3 != AffinityLevel.Neutral);
        
        if (interestingPairs.Count > 0)
        {
            // If there are Good/Bad pairs, trigger ALL of them!
            foreach (var pair in interestingPairs)
            {
                eventsToRun.Add(CreateEventForPair(pair.Item1, pair.Item2, pair.Item3));
            }
        }
        else
        {
            // If NO good/bad pairs, just pick ONE random neutral pair to show a daily life event
            var randomPair = pairs[Random.Range(0, pairs.Count)];
            eventsToRun.Add(CreateEventForPair(randomPair.Item1, randomPair.Item2, AffinityLevel.Neutral));
        }

        return eventsToRun;
    }

    private static GameEventData CreateEventForPair(BattleCharacter c1, BattleCharacter c2, AffinityLevel affinity)
    {
        GameEventData ev = ScriptableObject.CreateInstance<GameEventData>();
        string name1 = c1.baseData.typeName;
        string name2 = c2.baseData.typeName;
        
        // Randomly pick one of two templates (0 or 1)
        int templateId = Random.Range(0, 2);

        if (affinity == AffinityLevel.Good)
        {
            ev.eventName = "相性◎イベント";
            ev.eventType = EventType.StatChange;
            if (templateId == 0)
            {
                ev.eventText = $"{name1} と {name2} は息の合った連携を見せた！\n\n互いに励まし合い、やる気がみなぎっている！\n（HPが 20 回復した！）";
                ev.hpChange = 20;
            }
            else
            {
                ev.eventText = $"休憩中、{name1} と {name2} が深い話で意気投合している。\n\nお互いの理解が深まり、絆が強まった。\n（HPが 10 回復した！）";
                ev.hpChange = 10;
            }
        }
        else if (affinity == AffinityLevel.Bad)
        {
            ev.eventName = "相性✗イベント";
            ev.eventType = EventType.StatChange;
            if (templateId == 0)
            {
                ev.eventText = $"道中、{name1} と {name2} の意見が真っ向から対立した！\n\nギスギスした空気が流れ、パーティ全体が疲労した...\n（HPが 10 減った...）";
                ev.hpChange = -10;
            }
            else
            {
                ev.eventText = $"{name1} と {name2} がふざけて（？）小競り合いになり、うっかり武器がぶつかってしまった！\n\nケガをしてしまった...\n（HPが 20 減った...）";
                ev.hpChange = -20;
            }
        }
        else // Neutral
        {
            ev.eventName = "日常イベント";
            ev.eventType = EventType.DialogueOnly;
            if (templateId == 0)
            {
                ev.eventText = $"平和な道のりだ。\n\n{name1} と {name2} が今日の天気について語り合いながら歩いている。\n（特に何も起きなかった）";
                ev.hpChange = 0;
            }
            else
            {
                ev.eventText = $"静かな時間が流れている。\n\n{name1} と {name2} は無言だが、別に気まずいわけでもないようだ。\n（特に何も起きなかった）";
                ev.hpChange = 0;
            }
        }

        return ev;
    }
}
