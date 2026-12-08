using UnityEngine;

public class ChangeLevel : MonoBehaviour
{
    [SerializeField] SaveAndLoad saveSystem;
    void Awake()
    {
        saveSystem = GetComponent<SaveAndLoad>();
        saveSystem.Load();
    }
    public void RestartLevel()
    {
        GameScenesManager.Instance.ChangeScene(GameScenesManager.GameScreens.Level, GameManager.Instance.currentLevel);
    }
    public void NextLevel()
    {
        saveSystem.Save();
        GameManager.Instance.currentLevel += 1;
        RestartLevel();
    }

    public void SetStatsToDefault()
    {
        saveSystem.SetDefault();
    }
}
