using UnityEngine;

public class SwitchToDefaultStats : MonoBehaviour
{
    [SerializeField] playerStats Playerstats;
    [SerializeField] DefaultStats defaultStats;
    [SerializeField] UpgradeTracker upgrades;
    public void ResetStats()
    {
        Playerstats.damage = defaultStats.damage;
        Playerstats.armor = defaultStats.armor;
        Playerstats.health = defaultStats.health;
        Playerstats.MaxArmor = defaultStats.MaxArmor;
        Playerstats.MaxHealth = defaultStats.MaxHealth;
        Playerstats.speedMulti = defaultStats.speedMulti;
        upgrades.armor = 0;
        upgrades.health = 0;
        upgrades.speed = 0;
        upgrades.damage = 0;
    }
}
