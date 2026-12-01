using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUpgrade : MonoBehaviour
{
    [SerializeField] UpgradesSpawner Spawner;
    void Awake()
    {
        Spawner = FindAnyObjectByType<UpgradesSpawner>();
    }
    void Update()
    {
        if (Spawner.currentUpgrades <= 1)
        {
            Destroy(gameObject);
        }
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerMovement PM))
        {
            if (collision.gameObject.TryGetComponent<HealthTracker>(out HealthTracker HT))
            {
                HT.MaxHealth = HT.MaxHealth * 2;
                HT.Health = HT.MaxHealth;
                Spawner.currentUpgrades -= 1f;
                Destroy(gameObject);
            }
        }
    }
}
