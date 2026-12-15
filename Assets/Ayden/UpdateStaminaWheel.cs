using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class UpdateStaminaWheel : MonoBehaviour
{
    [SerializeField] ValueBar _staminaWheel;
    private PlayerMovement _pm;
    private void Awake()
    {
        _pm = GetComponent<PlayerMovement>();
        _staminaWheel.Setup(_pm.StaminaCurrent, _pm.StaminaMax);
    }
    private void Update()
    {
        _staminaWheel.SetValue(_pm.StaminaCurrent);
    }
}
