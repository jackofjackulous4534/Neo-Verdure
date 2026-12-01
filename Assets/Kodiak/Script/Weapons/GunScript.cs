using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GunScript : MonoBehaviour
{
    [SerializeField] int MaxAmmo = 25;
    [SerializeField] int Ammo;
    [SerializeField] float fireRate = 0.4f;
    [SerializeField] float reloadSpeed = 2f;
    [SerializeField] bool canShoot;
    [SerializeField] bool AutoReload;
    [SerializeField] GameObject Bullet;
    [SerializeField] GameObject Muzzle;
    public OrbitAnchorAndAimAtTarget orbitScript;
    void Awake()
    {
        orbitScript = GetComponent<OrbitAnchorAndAimAtTarget>();
    }
    public IEnumerator ShootBullet()
    {
        if (Ammo > 0 && canShoot)
        {
            canShoot = false;
            Ammo -= 1;
            Instantiate(Bullet, Muzzle.transform.position, transform.rotation);
            yield return new WaitForSeconds(fireRate);
            canShoot = true;
        }
    }

    public IEnumerator Reload()
    {
        if (Ammo < MaxAmmo)
        {
            yield return new WaitForSeconds(reloadSpeed);
            Ammo = MaxAmmo;
        }
    }
    void Update()
    {
        if (AutoReload && Ammo <= 0)
        {
            StartCoroutine(Reload());
        }
    }
}
