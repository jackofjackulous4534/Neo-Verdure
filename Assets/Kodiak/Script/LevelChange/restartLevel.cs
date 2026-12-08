using UnityEngine;

public class restartLevel : MonoBehaviour
{
    [SerializeField] HealthTracker health;
    [SerializeField] ChangeLevel changeL;

    void Awake()
    {
        health = GetComponent<HealthTracker>();
        changeL = GetComponent<ChangeLevel>();
    }

    void Update()
    {
        if (health.Health <= 0)
        {
            changeL.RestartLevel();
        }
    }
}
