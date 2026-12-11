using System;
using UnityEngine;

[Serializable]
public class EventData
{
    public int _ID;

    public string _Name;

    [TextArea] public string _Discription;

    [Header("*** Approve Parameter ***")]
    public int _AppElectricity;
    public int _AppMoney;
    public int _AppSatisfaction;
    public int _AppTrust;

    [Header("*** Reject Parameter ***")]
    public int _RejElectricity;
    public int _RejMoney;
    public int _RejSatisfaction;
    public int _RejTrust;
}