using UnityEngine;

public class restartLevelOnDeath : MonoBehaviour
{
    [SerializeField] HealthTracker health;
    [SerializeField] ChangeLevel changeL;

    void Awake()
    {
        health = GetComponent<HealthTracker>();
        changeL = GetComponent<ChangeLevel>();
        health.HealthZero += changeL.RestartLevel;
    }
}
