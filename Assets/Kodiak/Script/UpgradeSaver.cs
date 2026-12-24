using UnityEngine;

public class UpgradeSaver : MonoBehaviour
{
    [SerializeField] UpgradeTracker Upgrades;
    [SerializeField] LevelStartUpgrades startUpgrades;

    public void Load()
    {
        Upgrades.armor = startUpgrades.armor;
        Upgrades.health = startUpgrades.health;
        Upgrades.damage = startUpgrades.damage;
        Upgrades.speed = startUpgrades.speed;
    }
    public void Save()
    {
        startUpgrades.armor = Upgrades.armor;
        startUpgrades.health = Upgrades.health;
        startUpgrades.damage = Upgrades.damage;
        startUpgrades.speed = Upgrades.speed;
    }
}
