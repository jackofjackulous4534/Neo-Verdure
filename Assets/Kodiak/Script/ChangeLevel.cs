using UnityEngine;

public class ChangeLevel : MonoBehaviour
{
    [SerializeField] SaveAndLoad saveSystem;
    [SerializeField] UpgradeSaver saver;
    void Awake()
    {
        saveSystem = GetComponent<SaveAndLoad>();
        saveSystem.Load();
    }
    public void RestartLevel()
    {
        saver.Load();
        GameScenesManager.Instance.ChangeScene(GameScenesManager.GameScreens.Level, GameManager.Instance.currentLevel);
    }
    public void NextLevel()
    {
        saver.Save();
        saveSystem.Save();
        GameManager.Instance.currentLevel += 1;
        RestartLevel();
    }

    public void SetStatsToDefault()
    {
        saveSystem.SetDefault();
    }
}
