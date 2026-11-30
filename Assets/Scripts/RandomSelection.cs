using UnityEngine;
using Random = UnityEngine.Random;

public class RandomSelection : MonoBehaviour
{
    public static RandomSelection Instance { get; private set; }
    
    //提案書の複製前にdictionaryの_IDをランダムに取得し保存する
    [Header("*** Setting ***")]
    public int currentID {get ; private set;} // 色んなとこで使う

    void Awake()
    {
        Instance = this;
    }
    
    public int RandomizeID(int min, int max)
    {
        currentID = Random.Range(min, max);
        return currentID;
    }
}
