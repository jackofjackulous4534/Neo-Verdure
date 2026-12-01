using UnityEngine;

public class ArmorUpgrade : MonoBehaviour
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
                HT.MaxArmor = HT.MaxArmor * 2;
                HT.Armor = HT.MaxArmor;
                Spawner.currentUpgrades -= 1f;
                Destroy(gameObject);
            }
        }
    }
}
