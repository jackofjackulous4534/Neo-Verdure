using UnityEngine;

public class SwitchToDefaultStats : MonoBehaviour
{
    [SerializeField] playerStats playerstats; 
    public void ResetStats()
    {
        playerStats.SetStatsToDefault();
    }
}
