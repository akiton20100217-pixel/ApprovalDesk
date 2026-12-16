using System;
using System.Collections.Generic;
using UnityEngine;

public enum EndingPattern
{
    Money_0,
    Money_100,
    Electric_0,
    Electric_100,
    Satisfaction_0,
    Satisfaction_100,
    Reliability_0,
    Reliability_100,
    NormalEnding
}



[Serializable]
public class EndingContent
{
    public EndingPattern EndingPattern;
    public string title;
    public bool cleared;
    [TextArea(3, 6)] public string description;
}

[CreateAssetMenu(fileName = "ResultText", menuName = "Scriptable Objects/ResultText")]
public class ResultTextData : ScriptableObject
{
    [Header("*** Ending reached ***")]
    public EndingPattern currentEnding;
    
    [Header("end")]
    public List<EndingContent> EndingList = new List<EndingContent>(); 
    
    // 指定されたEndingPatternに対応するテキストデータを取得するメソッド
    public EndingContent GetCurrentEndingContent()
    {
        return EndingList.Find(x => x.EndingPattern == currentEnding);
    }
}
