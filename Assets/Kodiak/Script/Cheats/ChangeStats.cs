using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeStats : MonoBehaviour
{
    [SerializeField] playerStats stats;
    [SerializeField] Slider slider;
    [SerializeField] TextMeshProUGUI text;

    [Header("Optional, see tooltip for details.")]
    [Tooltip("If left blank the player object needs a PlayerServiceUploader attached.")]
    [SerializeField] SaveAndLoad _playerStatsChanger;
    void Start()
    {
        if (_playerStatsChanger) return; // Only search for player if no player is added by defualt.
        if (ServiceLocator.GetService(out PlayerServiceUploader player)) 
        {
            if (player.gameObject.TryGetComponent(out SaveAndLoad st)) _playerStatsChanger = st;
            else Debug.LogError("Player doesn't have ChangeStats component.");
        } 
        else Debug.LogError("No Player found.");
    }
    public void healthChanged(float value)
    {
        text.text = "Health: " + value;
        value = slider.value;
        stats.health = value;
        _playerStatsChanger.Load();
    }
    public void armorChanged(float value)
    {
        text.text = "Armor: " + value;
        value = slider.value;
        stats.armor = value;
        _playerStatsChanger.Load();
    }
    public void damageChanged(float value)
    {
        text.text = "Damage: " + value;
        value = slider.value;
        stats.damage = value;
        _playerStatsChanger.Load();
    }
    public void speedChanged(float value)
    {
        text.text = "Speed: " + value;
        value = slider.value;
        stats.speedMulti = value;
        _playerStatsChanger.Load();
    }
}
