using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SceneManager", menuName = "Scriptable Objects/SceneManager")]
public class SceneManager : ScriptableObject
{
    [Header("*** Scene Assets ***")]
#if UNITY_EDITOR
    [SerializeField] private UnityEditor.SceneAsset[] _SceneAssets;
#endif
    [SerializeField] public string[] _SceneNames;
    
    private void OnValidate()
    {
#if UNITY_EDITOR
        if (_SceneAssets != null)
        {
            _SceneNames = new string[_SceneAssets.Length];

            for (int i = 0; i < _SceneAssets.Length; i++)
            {
                if (_SceneAssets[i] != null)
                {
                    _SceneNames[i] = _SceneAssets[i].name;
                }
            }
        }
#endif
    }
    
    public void LoadScene(int SceneIndex)
    {
        //int LoadNumber = Array.IndexOf(_SceneNames, SceneIndex);

        UnityEngine.SceneManagement.SceneManager.LoadScene(_SceneNames[SceneIndex]);
    }
}
