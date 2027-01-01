using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class DeactivateInputMap : MonoBehaviour
{
    [SerializeField] InputActionAsset _act;
    [SerializeField] string _playerControllsMapName = "PlayerActions";

    public void ChangeInputMapEnable(bool state)
    {
        InputActionMap _playerControlls = _act.FindActionMap(_playerControllsMapName);
        if (_playerControlls == null)
        {
            Debug.LogError($"\"{_playerControllsMapName}\" is not a valid InputMap name.");
        }
        if (state)
        {
            _playerControlls.Enable();
        }
        else
        {
            _playerControlls.Disable();
        }
    }
}
