using UnityEngine;

public class SwitchToDefaultStats : MonoBehaviour
{
    [SerializeField] playerStats Playerstats;
    [SerializeField] DefaultStats defaultStats;
    public void ResetStats()
    {
        Playerstats.damage = defaultStats.damage;
        Playerstats.armor = defaultStats.armor;
        Playerstats.health = defaultStats.health;
        Playerstats.MaxArmor = defaultStats.MaxArmor;
        Playerstats.MaxHealth = defaultStats.MaxHealth;
        Playerstats.speedMulti = defaultStats.speedMulti;
    }
}
