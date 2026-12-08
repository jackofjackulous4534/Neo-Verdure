using UnityEngine;

[RequireComponent(typeof(HealthTracker))]
public class UpdateHealthBarUI : MonoBehaviour
{
    private HealthTracker _HT;
    [SerializeField] GameObject _healthDisplayObject;
    private IDisplaysValue _healthDisplay;
    [SerializeField] GameObject _armorDisplayObject;
    private IDisplaysValue _armorDisplay;

    private void Awake()
    {
        _HT = GetComponent<HealthTracker>();
    }
    private void Start()
    {
        _HT.HealthChanged += UpdateHealthBar;
        _HT.ArmorChanged += UpdateArmorBar;
        _HT.UpdateMaxHealth += UpdateMaxHealthBar;
        _HT.UpdateMaxArmor += UpdateMaxArmorBar;

        if (_healthDisplayObject.TryGetComponent(out IDisplaysValue hvd))
        {
            _healthDisplay = hvd;
        }
        else
        {
            Debug.LogError("_healthDistplayObject does not contain IDisplayValue");
        }
        if (_armorDisplayObject.TryGetComponent(out IDisplaysValue avd))
        {
            _armorDisplay = avd;
        }
        else
        {
            Debug.LogError("_armorDistplayObject does not contain IDisplayValue");
        }

        _healthDisplay.Setup(_HT.Health, _HT.MaxHealth);
        _armorDisplay.Setup(_HT.Armor, _HT.MaxArmor);
    }
    private void UpdateHealthBar(float newHealth)
    {
        _healthDisplay.SetValue(newHealth);
    }
    private void UpdateArmorBar(float newArmor)
    {
        _armorDisplay.SetValue(newArmor);
    }
    private void UpdateMaxHealthBar(float newMaxHealth)
    {
        _healthDisplay.Setup(_HT.Health, newMaxHealth);
    }
    private void UpdateMaxArmorBar(float newMaxArmor)
    {
        _healthDisplay.Setup(_HT.Armor, newMaxArmor);
    }
}
