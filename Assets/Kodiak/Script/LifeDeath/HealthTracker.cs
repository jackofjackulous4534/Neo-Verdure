using System;
using Unity.VisualScripting;
using UnityEngine;

public class HealthTracker : MonoBehaviour//, IHasTeam 
{
    [Header("Stats")]
    [SerializeField] AudioClip _hitSound;
    public float MaxHealth { get { return _maxHealth; } }
    [SerializeField] float _maxHealth = 5f;
    public float Health { get { return _health; } }
    [SerializeField] float _health = 5f;
    public float MaxArmor { get { return _maxArmor; } }
    [SerializeField] float _maxArmor = 5f;
    public float Armor { get { return _armor; } }
    [SerializeField] float _armor = 5f;

    public event Action HealthZero;
    public event Action<float> HealthChanged;
    public event Action<float> ArmorChanged;
    public event Action<float> UpdateMaxHealth;
    public event Action<float> UpdateMaxArmor;

    [SerializeField] playerStats playerStats;
    [SerializeField] DefaultStats defaultStats;
    //public PlayerTeams PlayerTeam { get { return _playerTeam; } }
    //[SerializeField] PlayerTeams _playerTeam = PlayerTeams.None;
    public void ResetStats()
    {
        if (defaultStats != null)
        {
            _maxArmor = defaultStats.MaxArmor;
            _maxHealth = defaultStats.MaxHealth;
            _health = defaultStats.health;
            _armor = defaultStats.armor;
        }
    }
    public void Load()
    {
        if (playerStats != null)
        {
            _maxArmor = playerStats.MaxArmor;
            _maxHealth = playerStats.MaxHealth;
            _health = playerStats.health;
            _armor = playerStats.armor;
        }
    }
    public void Save()
    {
        playerStats.MaxHealth = MaxHealth;
        playerStats.health = Health;
        playerStats.MaxArmor = MaxArmor;
        playerStats.armor = Armor;
    }
    public void TakeDamage(float damage)
    {
        SoundManager.Instance.PlaySFX(_hitSound, transform.position);
        if (Armor > 0)
        {
            //damage = damage * 0.7f;
            _armor = Mathf.Clamp(_armor - damage, 0, _maxArmor);
            ArmorChanged?.Invoke(_armor);
        }
        else
        {
            _health = Mathf.Clamp(_health - damage, 0, _maxHealth);
            HealthChanged?.Invoke(_health);
        }

        if (Health <= 0)
        {
            HealthZero?.Invoke();
        }
    }
    public void SetHealth(float MaxHealth, float Health)
    {
        _maxHealth = MaxHealth;
        _health = Health;
        HealthChanged?.Invoke(_health);
        UpdateMaxHealth?.Invoke(_maxHealth);
    }
    public void SetArmor(float MaxArmor, float Armor)
    {
        _maxArmor = MaxArmor;
        _armor = Armor;
        ArmorChanged?.Invoke(_armor);
        UpdateMaxArmor?.Invoke(_maxArmor);
    }
    public void Heal(float healAmount)
    {
        _health += healAmount;
        HealthChanged?.Invoke(_health);
    }
}
