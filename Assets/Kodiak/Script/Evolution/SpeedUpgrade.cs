using UnityEngine;

public class SpeedUpgrade : MonoBehaviour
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
            SoundManager.Instance.PlaySFX(_pickUp, transform.position);
            Instantiate(Title, transform.position, transform.rotation);
            PM.speedMulti = PM.speedMulti += 0.5f;
            Spawner.currentUpgrades -= 1f;
            tracker.speed += 1;
            Destroy(gameObject);
        }
    }
}
