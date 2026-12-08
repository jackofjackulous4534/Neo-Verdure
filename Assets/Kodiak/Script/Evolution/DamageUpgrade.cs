using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DamageUpgrade : MonoBehaviour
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
        if (collision.gameObject.TryGetComponent(out PlayerMovement Player))
        {
            if (collision.gameObject.TryGetComponent<MeleeAttack>(out MeleeAttack MA))
            {
                SoundManager.Instance.PlaySFX(_pickUp, transform.position);
                Instantiate(Title, transform.position, transform.rotation);
                MA.damage = MA.damage * 2f;
                Spawner.currentUpgrades -= 1f;
                tracker.damage += 1;
                Destroy(gameObject);
            }
        }
    }
}