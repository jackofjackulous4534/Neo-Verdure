using UnityEngine;
using UnityEngine.InputSystem;

public class DeactivateInputMap : MonoBehaviour
{
    [SerializeField] InputActionAsset _act;
    public void PauseIn()
    {
        _act.Disable();
    }
    public void PlayIn()
    {
        _act.Enable();
    }
}
