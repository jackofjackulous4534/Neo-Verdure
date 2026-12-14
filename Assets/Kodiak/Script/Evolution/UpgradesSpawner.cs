using System.Linq;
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
        upgradeOne = Random.Range(0, upgrades.Count());
        upgradeTwo = Random.Range(0, upgrades.Count());
    }
    void Update()
    {
        if (upgradeOne == upgradeTwo)
        {
            //Debug.Log("Reroll");
            upgradeOne = Random.Range(0, upgrades.Count());
            upgradeTwo = Random.Range(0, upgrades.Count());
        }
        if (upgradeOne != upgradeTwo && currentUpgrades == 0)
        {
            //Debug.Log("SpawnObjects");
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
