using UnityEngine;

public class SwitchToDefaultStats : MonoBehaviour
{
    [SerializeField] ChangeLevel levelChange;
    public void ResetStats()
    {
        levelChange.SetStatsToDefault();
    }
}
