using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(GameOverlayManager))]
[RequireComponent(typeof(PauseMenuToggle))]
[RequireComponent(typeof(DeactivateInputMap))]
public class StupidPauseClass : MonoBehaviour
{
    private GameOverlayManager _overlayManager;
    private PauseMenuToggle _pauseToggle;
    private DeactivateInputMap _playerInputDeactivator;

    private void Awake()
    {
        _overlayManager = GetComponent<GameOverlayManager>();
        _pauseToggle = GetComponent<PauseMenuToggle>();
        _playerInputDeactivator = GetComponent<DeactivateInputMap>();
    }

    public void PauseGame()
    {
        if (!enabled) return;
        _overlayManager.SetOverlay(1);
        _playerInputDeactivator.ChangeInputMapEnable(false);
        _pauseToggle.Pause();
    }
    public void ResumeGame()
    {
        if (!enabled) return;
        _overlayManager.SetOverlay(0);
        _playerInputDeactivator.ChangeInputMapEnable(true);
        _pauseToggle.Resume();
    }

    public void InputPauseGame(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        PauseGame();
    }
    public void InputResumeGame(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        ResumeGame();
    }
    public void InputToggleGame(InputAction.CallbackContext ctx)
    {
        //Debug.Log("Toggler called");
        if (!ctx.performed) return;
        if (_pauseToggle.Toggled) ResumeGame();
        else PauseGame();
    }
}
