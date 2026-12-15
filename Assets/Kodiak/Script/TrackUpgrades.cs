using TMPro;
using UnityEngine;

public class TrackUpgrades : MonoBehaviour
{
    [SerializeField] UpgradeTracker tracker;
    [SerializeField] TextMeshProUGUI _healthText;
    [SerializeField] TextMeshProUGUI _armorText;
    [SerializeField] TextMeshProUGUI _speedText;
    [SerializeField] TextMeshProUGUI _damageText;

    void Update()
    {
        _healthText.text = tracker.health + "x";
        _armorText.text = tracker.armor + "x";
        _speedText.text = tracker.speed + "x";
        _damageText.text = tracker.damage + "x";
    }
}
