using UnityEngine;
using UnityEditor;

public class MbtiDataGenerator
{
    [MenuItem("MbtiQuest/Generate MBTI Characters")]
    public static void GenerateData()
    {
        string dataPath = "Assets/Data/Characters";
        if (!AssetDatabase.IsValidFolder("Assets/Data")) AssetDatabase.CreateFolder("Assets", "Data");
        if (!AssetDatabase.IsValidFolder(dataPath)) AssetDatabase.CreateFolder("Assets/Data", "Characters");


        MbtiCharacterData intj = ScriptableObject.CreateInstance<MbtiCharacterData>();
        intj.typeName = "INTJ";
        intj.jobTitle = "建築家";
        intj.description = "孤高の戦略家。長期ビジョンを描き黙々と実行する完璧主義者";
        intj.baseHP = 100;
        intj.baseAttack = 10;
        intj.baseMagic = 20;
        intj.baseDefense = 5;
        AssetDatabase.CreateAsset(intj, $"{dataPath}/Char_INTJ.asset");

        MbtiCharacterData intp = ScriptableObject.CreateInstance<MbtiCharacterData>();
        intp.typeName = "INTP";
        intp.jobTitle = "論理学者";
        intp.description = "効率重視の知的探究者。理論と分析に没頭するIQ高めのオタク気質";
        intp.baseHP = 100;
        intp.baseAttack = 10;
        intp.baseMagic = 20;
        intp.baseDefense = 5;
        AssetDatabase.CreateAsset(intp, $"{dataPath}/Char_INTP.asset");

        MbtiCharacterData entj = ScriptableObject.CreateInstance<MbtiCharacterData>();
        entj.typeName = "ENTJ";
        entj.jobTitle = "指揮官";
        entj.description = "主導権を握るカリスマリーダー。目標への推進力と統率力が抜群";
        entj.baseHP = 120;
        entj.baseAttack = 20;
        entj.baseMagic = 10;
        entj.baseDefense = 5;
        AssetDatabase.CreateAsset(entj, $"{dataPath}/Char_ENTJ.asset");

        MbtiCharacterData entp = ScriptableObject.CreateInstance<MbtiCharacterData>();
        entp.typeName = "ENTP";
        entp.jobTitle = "討論者";
        entp.description = "ドSな論争好き！陽気サイコパス！好奇心と反骨心で議論を楽しむ";
        entp.baseHP = 100;
        entp.baseAttack = 10;
        entp.baseMagic = 20;
        entp.baseDefense = 5;
        AssetDatabase.CreateAsset(entp, $"{dataPath}/Char_ENTP.asset");

        MbtiCharacterData infj = ScriptableObject.CreateInstance<MbtiCharacterData>();
        infj.typeName = "INFJ";
        infj.jobTitle = "提唱者";
        infj.description = "希少な理想主義者。深い洞察と共感力で人の心に寄り添うメンター";
        infj.baseHP = 100;
        infj.baseAttack = 10;
        infj.baseMagic = 20;
        infj.baseDefense = 5;
        AssetDatabase.CreateAsset(infj, $"{dataPath}/Char_INFJ.asset");

        MbtiCharacterData infp = ScriptableObject.CreateInstance<MbtiCharacterData>();
        infp.typeName = "INFP";
        infp.jobTitle = "仲介者";
        infp.description = "理想と共感を大切にするロマンチスト。独自の価値観を持つ夢想家";
        infp.baseHP = 100;
        infp.baseAttack = 10;
        infp.baseMagic = 20;
        infp.baseDefense = 5;
        AssetDatabase.CreateAsset(infp, $"{dataPath}/Char_INFP.asset");

        MbtiCharacterData enfj = ScriptableObject.CreateInstance<MbtiCharacterData>();
        enfj.typeName = "ENFJ";
        enfj.jobTitle = "主人公";
        enfj.description = "天性の指導者。情熱とカリスマで周りを鼓舞するエンパス型リーダー";
        enfj.baseHP = 120;
        enfj.baseAttack = 20;
        enfj.baseMagic = 10;
        enfj.baseDefense = 5;
        AssetDatabase.CreateAsset(enfj, $"{dataPath}/Char_ENFJ.asset");

        MbtiCharacterData enfp = ScriptableObject.CreateInstance<MbtiCharacterData>();
        enfp.typeName = "ENFP";
        enfp.jobTitle = "運動家";
        enfp.description = "自由奔放な情熱家。好奇心と共感力で世界を広げるムードメーカー";
        enfp.baseHP = 100;
        enfp.baseAttack = 10;
        enfp.baseMagic = 20;
        enfp.baseDefense = 5;
        AssetDatabase.CreateAsset(enfp, $"{dataPath}/Char_ENFP.asset");

        MbtiCharacterData istj = ScriptableObject.CreateInstance<MbtiCharacterData>();
        istj.typeName = "ISTJ";
        istj.jobTitle = "ロジスティシャン";
        istj.description = "几帳面で責任感の塊。ルールと事実を大切にする信頼の番人";
        istj.baseHP = 100;
        istj.baseAttack = 10;
        istj.baseMagic = 20;
        istj.baseDefense = 5;
        AssetDatabase.CreateAsset(istj, $"{dataPath}/Char_ISTJ.asset");

        MbtiCharacterData isfj = ScriptableObject.CreateInstance<MbtiCharacterData>();
        isfj.typeName = "ISFJ";
        isfj.jobTitle = "擁護者";
        isfj.description = "献身的な守護者。陰ながら人を支え続ける思いやりの塊";
        isfj.baseHP = 100;
        isfj.baseAttack = 10;
        isfj.baseMagic = 20;
        isfj.baseDefense = 5;
        AssetDatabase.CreateAsset(isfj, $"{dataPath}/Char_ISFJ.asset");

        MbtiCharacterData estj = ScriptableObject.CreateInstance<MbtiCharacterData>();
        estj.typeName = "ESTJ";
        estj.jobTitle = "幹部";
        estj.description = "統率と秩序のプロ。ルールを守り組織をまとめる頼れる幹部";
        estj.baseHP = 120;
        estj.baseAttack = 20;
        estj.baseMagic = 10;
        estj.baseDefense = 5;
        AssetDatabase.CreateAsset(estj, $"{dataPath}/Char_ESTJ.asset");

        MbtiCharacterData esfj = ScriptableObject.CreateInstance<MbtiCharacterData>();
        esfj.typeName = "ESFJ";
        esfj.jobTitle = "領事";
        esfj.description = "社交的な世話焼き。周囲の調和を大切にする温かいコミュニティの核";
        esfj.baseHP = 120;
        esfj.baseAttack = 20;
        esfj.baseMagic = 10;
        esfj.baseDefense = 5;
        AssetDatabase.CreateAsset(esfj, $"{dataPath}/Char_ESFJ.asset");

        MbtiCharacterData istp = ScriptableObject.CreateInstance<MbtiCharacterData>();
        istp.typeName = "ISTP";
        istp.jobTitle = "巨匠";
        istp.description = "無口な天才職人。ツールと技術で問題を解決するクールな実用主義者";
        istp.baseHP = 120;
        istp.baseAttack = 20;
        istp.baseMagic = 10;
        istp.baseDefense = 5;
        AssetDatabase.CreateAsset(istp, $"{dataPath}/Char_ISTP.asset");

        MbtiCharacterData isfp = ScriptableObject.CreateInstance<MbtiCharacterData>();
        isfp.typeName = "ISFP";
        isfp.jobTitle = "冒険家";
        isfp.description = "感性豊かなアーティスト。今この瞬間の美しさを大切にする穏やかな探検家";
        isfp.baseHP = 120;
        isfp.baseAttack = 20;
        isfp.baseMagic = 10;
        isfp.baseDefense = 5;
        AssetDatabase.CreateAsset(isfp, $"{dataPath}/Char_ISFP.asset");

        MbtiCharacterData estp = ScriptableObject.CreateInstance<MbtiCharacterData>();
        estp.typeName = "ESTP";
        estp.jobTitle = "起業家";
        estp.description = "大胆不敵なアドレナリン中毒。現場型のエネルギッシュなトラブルシューター";
        estp.baseHP = 120;
        estp.baseAttack = 20;
        estp.baseMagic = 10;
        estp.baseDefense = 5;
        AssetDatabase.CreateAsset(estp, $"{dataPath}/Char_ESTP.asset");

        MbtiCharacterData esfp = ScriptableObject.CreateInstance<MbtiCharacterData>();
        esfp.typeName = "ESFP";
        esfp.jobTitle = "エンターテイナー";
        esfp.description = "場を盛り上げる天性のパーティーピーポー。今を全力で楽しむポジティブの塊";
        esfp.baseHP = 120;
        esfp.baseAttack = 20;
        esfp.baseMagic = 10;
        esfp.baseDefense = 5;
        AssetDatabase.CreateAsset(esfp, $"{dataPath}/Char_ESFP.asset");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("16人のMBTIキャラクターデータが生成されました！ Assets/Data/Characters を確認してください。");
    }
}
