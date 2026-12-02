using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(playerAttackInput))]
[RequireComponent(typeof(CircleCollider2D))]
public class PickUpGun : MonoBehaviour
{
    private playerAttackInput playerA;
    void Awake()
    {
        playerA = GetComponent<playerAttackInput>();
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent(out GunScript GS))
        {
            playerA.gun = GS.GetComponent<GunScript>();
            playerA.gun.Owner = transform;
            if (playerA.gun.Owner != null)
            {
                playerA.gun.orbitScript.targetTransform = playerA.gun.Owner;
                playerA.gun.orbitScript.orbitAnchorTransform = playerA.gun.Owner;
            }
        }
    }
    public void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.collider.TryGetComponent(out GunScript GS) && playerA.hasGun == false)
        {
            playerA.gun = null;
            playerA.gun.Owner = null;
        }
    }
}
