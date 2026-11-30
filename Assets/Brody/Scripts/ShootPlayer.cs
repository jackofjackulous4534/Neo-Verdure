using UnityEngine;
using UnityEngine.InputSystem;

public class ShootPlayer : MonoBehaviour
{
    private GunScript gunScript;
    [SerializeField] Transform Player;
    private void Awake()
    {
        gunScript = GetComponent<GunScript>();
    }
    public void Update()
    {
        float playerDistance = Vector2.Distance(transform.position, Player.position);
        if (playerDistance <= 5)
        {
            StartCoroutine(gunScript.ShootBullet());
        }
    }
}
