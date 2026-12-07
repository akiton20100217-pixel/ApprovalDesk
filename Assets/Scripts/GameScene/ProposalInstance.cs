using TMPro;
using UnityEngine;

public class ProposalInstance : MonoBehaviour
{
    //提案書の複製を作成するクラス
    
    [Header("*** Proposal Instance Settings ***")]
    [SerializeField] private GameObject _ProposalPrefab;
    [SerializeField] private Transform _InstancePoint;
    [SerializeField] private Canvas _Canvas; //キャンバスの参照を追加

    [HideInInspector] public bool _IsProposalActive; //提案書prefabがシーン内にあるか
    [HideInInspector] public int _ProposalCount; //ゲームクリアの判定に使う変数
    [HideInInspector] public GameObject _InstantProposal;
    
    [Header("*** ProposalID ***")]
    [SerializeField] private int _ProposalID;

    [Header("*** Proposal TextUI Settings ***")] //提案書の複製時の文章
    [SerializeField] private TextMeshProUGUI _NameText, _DescriptionText;
    
    [Header("*** Class Setting ***")]
    [SerializeField] private PrefabProposal _prefabProposal;
    [SerializeField] private EventDataBase _eventDataBase;

    void Start()
    {
        _ProposalCount = 0;
        _IsProposalActive = false;

        NextProposal(); //最初の提案書を生成する
    }

    public void NextProposal()
    {
        //提案書がシーン内にない場合、提案書を生成する
        if (_IsProposalActive == false)
        {
            //RandomでDictionaryから_IDを選出しClass内の変数に保存
            RandomSelection.Instance.RandomizeID(0, _eventDataBase._Events.Count); //ここでランダム選出のIDが返ってくる
            _ProposalID = RandomSelection.Instance.currentID;
            Debug.Log("RandomSelection ID:" + RandomSelection.Instance.currentID);
            Debug.Log("ProposalInstance ID:" + _ProposalID);
            
            //ここに提案書のprefabのTMPのtextを_ProposalIDと同じ要素のtextにする
            _prefabProposal._Name.text = _eventDataBase._Events[_ProposalID]._Name;
            _prefabProposal._Discription.text = _eventDataBase._Events[_ProposalID]._Discription;
            
            _InstantProposal = Instantiate(_ProposalPrefab, _InstancePoint.position, Quaternion.identity, _Canvas.transform);
            _IsProposalActive = true;
        }
    }
}