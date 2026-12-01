using Unity.ProjectAuditor.Editor.Core;
using UnityEngine;

public class UpgradesSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] upgrades;
    [SerializeField] GameObject posOne;
    [SerializeField] GameObject posTwo;
    [SerializeField] int upgradeOne;
    [SerializeField] int upgradeTwo;
    public float currentUpgrades;
    void Awake()
    {
        upgradeOne = Random.Range(0, 3);
        upgradeTwo = Random.Range(0, 3);
    }
    void Update()
    {
        if (upgradeOne == upgradeTwo)
        {
            upgradeOne = Random.Range(0, 3);
            upgradeTwo = Random.Range(0, 3);
        }
        if (upgradeOne != upgradeTwo && currentUpgrades == 0)
        {
            SpawnOne();
            SpawnTwo();
        }
    }
    void SpawnOne()
    {
        Instantiate(upgrades[upgradeOne], posOne.transform.position, Quaternion.identity);
        currentUpgrades += 1f;
    }
    void SpawnTwo()
    {
        Instantiate(upgrades[upgradeTwo], posTwo.transform.position, Quaternion.identity);
        currentUpgrades += 1f;
    }
}
