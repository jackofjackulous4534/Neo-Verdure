using NaughtyAttributes;
using UnityEngine;

public class PauseGameOnStart : MonoBehaviour
{
    [Required][SerializeField] DeactivateInputMap _inputDeactivator;
    [Required][SerializeField] PauseMenuToggle _gamePauser;
    [Required][SerializeField] StupidPauseClass _pauseMenuPauser;

    private void Start()
    {
        _pauseMenuPauser.enabled = false;
        _inputDeactivator.ChangeInputMapEnable(false);
        _gamePauser.Pause();
    }

    public void ResumeGame()
    {
        _gamePauser.Resume();
        _inputDeactivator.ChangeInputMapEnable(true);
        _pauseMenuPauser.enabled = true;
    }
}
