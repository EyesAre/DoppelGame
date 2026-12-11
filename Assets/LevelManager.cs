using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static int unlockedLevel;
    [SerializeField] private int inspectorUnlockedLevel;
    private static LevelManager instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        Debug.Log(unlockedLevel);
    }

    void Update()
    {
        inspectorUnlockedLevel = unlockedLevel;
    }

    public static void UnlockNextLevel(int currentLevel)
    {
        if (currentLevel == unlockedLevel)
        {
            unlockedLevel = currentLevel + 1;

            PlayerPrefs.SetInt("UnlockedLevel", unlockedLevel);
            PlayerPrefs.Save();
            Debug.Log(unlockedLevel);
        }
    }
    
}
