using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class EnableActionMapsOnStartup : MonoBehaviour
{
    private PlayerInput _pi;
    private void Awake()
    {
        _pi = GetComponent<PlayerInput>();
        _pi.actions.Enable();
    }
}
