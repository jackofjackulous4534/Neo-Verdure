using UnityEngine;
using TMPro;


public class StatDisplay : MonoBehaviour
{
    public playerStats stats;
    public TextMeshProUGUI MHealth;
    public TextMeshProUGUI Health;
    public TextMeshProUGUI Attack;
    public TextMeshProUGUI Armor;
    public TextMeshProUGUI speed;
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MHealth.text = "" + stats.MaxHealth;
        Health.text = "" + stats.health;
        Attack.text = "" + stats.damage;
        Armor.text = "" + stats.armor;
        speed.text = "" + stats.speedMulti;

    }
}
