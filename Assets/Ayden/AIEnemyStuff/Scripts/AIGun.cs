using System.Collections;
using UnityEngine;

public class AIGun : MonoBehaviour
{
    [Header("GunStats")]
    [SerializeField] int _maxAmmo = 25;
    [SerializeField] int _ammo;
    [SerializeField] float _fireRate = 0.4f;
    [SerializeField] float _reloadSpeed = 2f;
    [SerializeField] bool _canShoot = true;
    [SerializeField] bool _autoReload = true;

    [Header("")]
    [SerializeField] GameObject _bulletPrefab;
    [SerializeField] GameObject _muzzle;
    [SerializeField] AudioClip _shootSound;

    private bool _isReloading = false;

    public IEnumerator ShootBullet()
    {
        if (_ammo > 0 && _canShoot)
        {
            _canShoot = false;
            _ammo -= 1;
            SoundManager.Instance.PlaySFX(_shootSound, transform.position);
            Instantiate(_bulletPrefab, _muzzle.transform.position, _muzzle.transform.rotation);
            yield return new WaitForSeconds(_fireRate);
            _canShoot = true;
        }
        if (_autoReload && _ammo <= 0)
        {
            StartCoroutine(Reload());
        }
    }

    public IEnumerator Reload()
    {
        if (_isReloading) yield break;
        _isReloading = true;
        if (_ammo < _maxAmmo)
        {
            yield return new WaitForSeconds(_reloadSpeed);
            _ammo = _maxAmmo;
        }
        _isReloading = false;
    }
}
