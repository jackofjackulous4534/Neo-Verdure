using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

public class StopGameplayForDialogue : MonoBehaviour
{
    [Required][SerializeField] TextBox _dialogueBox;
    [Required][SerializeField] GameDialogue _dialogue;
    [Required][SerializeField] DeactivateInputMap _inputDeactivator;
    [Required][SerializeField] PauseMenuToggle _gamePauser;

    [Required][SerializeField] StupidPauseClass _pauseMenuPauser;


    //[Button(enabledMode: EButtonEnableMode.Playmode)]
    public void TriggerTextInterlude()
    {
        _pauseMenuPauser.enabled = false;
        _inputDeactivator.ChangeInputMapEnable(false);
        _gamePauser.Pause();

        _dialogueBox.FinalSentanceFinished += EndTextInterlude;
        _dialogueBox.gameObject.SetActive(true);
        _dialogueBox.SetupTextBox(_dialogue);
    }

    public void EndTextInterlude()
    {
        _dialogueBox.FinalSentanceFinished -= EndTextInterlude;
        _dialogueBox.gameObject.SetActive(false);
        _gamePauser.Resume();
        _inputDeactivator.ChangeInputMapEnable(true);
        _pauseMenuPauser.enabled = true;
    }

    public void InputNextSentance(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            _dialogueBox.NextSentance();
        }
    }
}
