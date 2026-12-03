using TMPro;
using UnityEngine;

public class PrefabProposal : MonoBehaviour
{
    [Header("*** TextArea Setting ***")]
    [SerializeField] private TextMeshProUGUI _Nametext;
    [SerializeField] private TextMeshProUGUI _Discriptiontext;

    public TextMeshProUGUI _Name => _Nametext;
    public TextMeshProUGUI _Discription => _Discriptiontext;
}
