using UnityEngine;

public class SpeedUpgrade : MonoBehaviour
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
            PM.speedMulti = PM.speedMulti += 0.5f;
            Spawner.currentUpgrades -= 1f;
            Destroy(gameObject);
        }
    }
}
