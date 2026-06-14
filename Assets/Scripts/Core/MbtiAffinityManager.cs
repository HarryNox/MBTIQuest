using UnityEngine;
using System.Collections.Generic;

public enum AffinityLevel { Good, Bad, Neutral }

public static class MbtiAffinityManager
{
    public static Dictionary<string, AffinityLevel> Affinities = new Dictionary<string, AffinityLevel>()
    {
        { "INTJ_ENTP", AffinityLevel.Good },
        { "INTJ_INFJ", AffinityLevel.Good },
        { "INTJ_ISFP", AffinityLevel.Bad },
        { "INTJ_ESFP", AffinityLevel.Bad },
        { "INTP_ENTJ", AffinityLevel.Good },
        { "INTP_ENFJ", AffinityLevel.Good },
        { "INTP_ISFJ", AffinityLevel.Bad },
        { "INTP_ESFJ", AffinityLevel.Bad },
        { "ENTJ_INTP", AffinityLevel.Good },
        { "ENTJ_INFP", AffinityLevel.Good },
        { "ENTJ_INTJ", AffinityLevel.Bad },
        { "ENTJ_ISFP", AffinityLevel.Bad },
        { "ENTP_INTJ", AffinityLevel.Good },
        { "ENTP_ISFP", AffinityLevel.Good },
        { "ENTP_INTP", AffinityLevel.Bad },
        { "ENTP_ISFJ", AffinityLevel.Bad },
        { "INFJ_ENFP", AffinityLevel.Good },
        { "INFJ_INTJ", AffinityLevel.Good },
        { "INFJ_ISFP", AffinityLevel.Bad },
        { "INFJ_ESTP", AffinityLevel.Bad },
        { "INFP_ENFJ", AffinityLevel.Good },
        { "INFP_ESTP", AffinityLevel.Good },
        { "INFP_ISFJ", AffinityLevel.Bad },
        { "INFP_ESTJ", AffinityLevel.Bad },
        { "ENFJ_INFP", AffinityLevel.Good },
        { "ENFJ_ISTJ", AffinityLevel.Good },
        { "ENFJ_INFJ", AffinityLevel.Bad },
        { "ENFJ_ISTP", AffinityLevel.Bad },
        { "ENFP_INFJ", AffinityLevel.Good },
        { "ENFP_ISFP", AffinityLevel.Good },
        { "ENFP_ISTJ", AffinityLevel.Bad },
        { "ENFP_INTJ", AffinityLevel.Bad },
        { "ISTJ_ESTP", AffinityLevel.Good },
        { "ISTJ_ESFP", AffinityLevel.Good },
        { "ISTJ_INFJ", AffinityLevel.Bad },
        { "ISTJ_ENFP", AffinityLevel.Bad },
        { "ISFJ_ESTP", AffinityLevel.Good },
        { "ISFJ_ESFP", AffinityLevel.Good },
        { "ISFJ_INFP", AffinityLevel.Bad },
        { "ISFJ_ENTP", AffinityLevel.Bad },
        { "ESTJ_ISTP", AffinityLevel.Good },
        { "ESTJ_ISFP", AffinityLevel.Good },
        { "ESTJ_INFJ", AffinityLevel.Bad },
        { "ESTJ_INFP", AffinityLevel.Bad },
        { "ESFJ_ISFP", AffinityLevel.Good },
        { "ESFJ_ISTP", AffinityLevel.Good },
        { "ESFJ_INTJ", AffinityLevel.Bad },
        { "ESFJ_INTP", AffinityLevel.Bad },
        { "ISTP_ESTJ", AffinityLevel.Good },
        { "ISTP_ESFJ", AffinityLevel.Good },
        { "ISTP_ENFJ", AffinityLevel.Bad },
        { "ISTP_ENFP", AffinityLevel.Bad },
        { "ISFP_ENFJ", AffinityLevel.Good },
        { "ISFP_ESTJ", AffinityLevel.Good },
        { "ISFP_ENTP", AffinityLevel.Bad },
        { "ISFP_ENTJ", AffinityLevel.Bad },
        { "ESTP_ISFJ", AffinityLevel.Good },
        { "ESTP_ISTJ", AffinityLevel.Good },
        { "ESTP_INFP", AffinityLevel.Bad },
        { "ESTP_INFJ", AffinityLevel.Bad },
        { "ESFP_ISTJ", AffinityLevel.Good },
        { "ESFP_ISFJ", AffinityLevel.Good },
        { "ESFP_ENFP", AffinityLevel.Bad },
        { "ESFP_INTJ", AffinityLevel.Bad },
    };

    public static AffinityLevel GetAffinity(string mbti1, string mbti2)
    {
        string key1 = mbti1 + "_" + mbti2;
        string key2 = mbti2 + "_" + mbti1;
        if (Affinities.ContainsKey(key1)) return Affinities[key1];
        if (Affinities.ContainsKey(key2)) return Affinities[key2];
        return AffinityLevel.Neutral;
    }
}
