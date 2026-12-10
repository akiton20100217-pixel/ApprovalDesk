using UnityEngine;

public class TitleManager : MonoBehaviour
{
    [Header("*** Class Settings***")]
    public SceneManager _SceneManager;

    public void OnGameStartButton()
    {
        _SceneManager.LoadScene(0);
    }

    public void OnSettingsButton()
    {
        
    }

    public void OnTutorialButton()
    {
        
    }

    public void OnExitButton()
    {
        Application.Quit();
        //↓確認用
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
