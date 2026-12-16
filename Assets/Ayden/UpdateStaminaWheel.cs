using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class UpdateStaminaWheel : MonoBehaviour
{
    [SerializeField] ValueBar _staminaWheel;
    private PlayerMovement _pm;
    private void Awake()
    {
        _pm = GetComponent<PlayerMovement>();
        _pm.StaminaMaxChanged += (float current,float newMax) => { _staminaWheel.Setup(current, newMax); };
        _pm.StaminaChanged += _staminaWheel.SetValue;
    }
}
