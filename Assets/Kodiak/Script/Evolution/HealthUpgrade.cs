using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUpgrade : MonoBehaviour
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
                HT.SetHealth(HT.MaxHealth * 2, HT.MaxHealth * 2);
                Spawner.currentUpgrades -= 1f;
                tracker.health += 1;
                Destroy(gameObject);
            }
        }
    }
}
