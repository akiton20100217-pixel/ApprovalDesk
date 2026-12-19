using UnityEngine;

public class ParameterManager : MonoBehaviour
{
    [Header("*** Parameters ***")]
    public int _Electricity { get;　private set; } = 50;
    public int _Money { get; private set; } = 50;
    public int _Satisfaction { get; private set; } = 50;
    public int _Reliability { get; private set; } = 50;

    [Header("*** Class Setting ***")]
    public SceneManager _sceneManager;
    public EventDataBase _eventDataBase;
    public RandomSelection _randomSelection;
    public ProposalInstance _proposalInstance;
    public ResultTextData _resultTextData;
    

    public void ApplyProposal(bool isApproved)
    {
        int randomID = _proposalInstance.RandomSelectionID;
        
        if (isApproved == true)
        {
            _Electricity += _eventDataBase._Events[randomID]._AppElectricity;
            _Money += _eventDataBase._Events[randomID]._AppMoney;
            _Satisfaction += _eventDataBase._Events[randomID]._AppSatisfaction;
            _Reliability += _eventDataBase._Events[randomID]._AppTrust;
        }
        if (isApproved == false)
        {
            _Electricity += _eventDataBase._Events[randomID]._RejElectricity;
            _Money +=  _eventDataBase._Events[randomID]._RejMoney;
            _Satisfaction += _eventDataBase._Events[randomID]._RejSatisfaction;
            _Reliability += _eventDataBase._Events[randomID]._AppTrust;
        }

        ClampValue();

        CheckParameters();
    }

    void ClampValue()
    {
        _Money = Mathf.Clamp(_Money, 0, 100);
        _Electricity = Mathf.Clamp(_Electricity, 0, 100);
        _Satisfaction = Mathf.Clamp(_Satisfaction, 0, 100);
        _Reliability = Mathf.Clamp(_Reliability, 0, 100);
    }
    
    void CheckParameters()
    {
        EndingPattern? ending = DetermineEnding();

        // どの条件にも当てはまらなければ何もしない
        if (ending == null) return;

        _resultTextData.currentEnding = ending.Value;
        GoResult();
    }
    
    EndingPattern? DetermineEnding()
    {
        // 将来、複合条件（例：金と電気が同時に100）はここ（一番上）に追加する
        // if (_Money >= 100 && _Electricity >= 100) return EndingPattern.○○;

        if (_Reliability <= 0)    return EndingPattern.Reliability_0;
        if (_Reliability >= 100)  return EndingPattern.Reliability_100;

        if (_Satisfaction <= 0)   return EndingPattern.Satisfaction_0;
        if (_Satisfaction >= 100) return EndingPattern.Satisfaction_100;

        if (_Electricity <= 0)    return EndingPattern.Electric_0;
        if (_Electricity >= 100)  return EndingPattern.Electric_100;

        if (_Money <= 0)          return EndingPattern.Money_0;
        if (_Money >= 100)        return EndingPattern.Money_100;

        return null;
    }
    
    void GoResult()
    {
        _sceneManager.LoadScene(2);
        Debug.Log("Game Over!");
    }
}
