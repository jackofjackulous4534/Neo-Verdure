using UnityEngine;

public class ArmorUpgrade : MonoBehaviour
{
    [SerializeField] UpgradesSpawner Spawner;
    [SerializeField] GameObject Title;
    [SerializeField] AudioClip _pickUp;
    [SerializeField] UpgradeTracker tracker;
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
                SoundManager.Instance.PlaySFX(_pickUp, transform.position);
                Instantiate(Title, transform.position, transform.rotation);
                HT.SetArmor(HT.MaxArmor * 2, HT.MaxArmor * 2);
                Spawner.currentUpgrades -= 1f;
                tracker.armor += 1;
                Destroy(gameObject);
            }
        }
    }
}
