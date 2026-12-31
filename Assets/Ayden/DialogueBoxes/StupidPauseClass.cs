using UnityEngine;
using UnityEngine.InputSystem;

public class StupidPauseClass : MonoBehaviour
{
    [SerializeField] GameOverlayManager _overlayManager;
    [SerializeField] PauseMenuToggle _pauseToggle;

    public void DoAPause(InputAction.CallbackContext ctx)
    {
        if (!(_overlayManager && _pauseToggle))
        {
            Debug.LogError("Missing stuff");
            return;
        }
        if (!ctx.performed) return;
        Debug.Log("Pausing the dumb game");
        _overlayManager.SetOverlay(1);
        _pauseToggle.Pause();
    }
}
