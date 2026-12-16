using TMPro;
using UnityEngine;

public class ResultManager : MonoBehaviour
{
    [Header("*** Texts ***")] 
    [SerializeField] private TextMeshProUGUI _HeaderText;
    [SerializeField] private TextMeshProUGUI _ResultText;
    [SerializeField] private TextMeshProUGUI _ClearText;
    
    [Header("*** Class Settings ***")] [SerializeField]
    private SceneManager _sceneManager;

    [Header("*** Data ***")]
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
            _ClearText.text = content.cleared == true ? "Game Clear" : "Game Over";
        }
        else
        {
            Debug.LogWarning("該当するエンディングデータが登録されていません");
        }
    }
    
    public void OnReStartButton()
    {
        _sceneManager.LoadScene(0);
    }

    public void OnTitleButton()
    {
        _sceneManager.LoadScene(1);
    }
}
