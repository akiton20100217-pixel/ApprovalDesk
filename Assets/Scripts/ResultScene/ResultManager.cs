using TMPro;
using UnityEngine;

public class ResultManager : MonoBehaviour
{
    [Header("*** Header Text ***")] [SerializeField]
    private TextMeshProUGUI _HeaderText;
    //[SerializeField] private string _BadEndText;
    //[SerializeField] private string _NormalEndText;

    [Header("*** Main Text ***")] [SerializeField]
    private TextMeshProUGUI _ResultText;

    [Header("*** Class Settings ***")] [SerializeField]
    private SceneManager _sceneManager;

    [SerializeField] private ResultTextData _resultTextData;
    
    private void Start()
    {
        if (_resultTextData == null) return;

        // データベースから今回到達したエンディングの情報を取得
        EndingContent content = _resultTextData.GetCurrentEndingContent();

        if (content != null)
        {
            _HeaderText.text = content.title;
            _ResultText.text = content.description;
        }
        else
        {
            Debug.LogWarning("該当するエンディングデータが登録されていません");
        }
    }
}
