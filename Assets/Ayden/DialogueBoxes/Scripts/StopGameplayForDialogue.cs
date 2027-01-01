using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PauseMenuToggle))]
[RequireComponent(typeof(DeactivateInputMap))]
[RequireComponent(typeof(StupidPauseClass))]
public class StopGameplayForDialogue : MonoBehaviour
{
    [Required][SerializeField] TextBox _dialogueBox;
    [Label("Default text dialogue")][Required][SerializeField] GameDialogue _dialogue;
    [InfoBox("(The default text should never be used, lol)", EInfoBoxType.Normal)]
    private DeactivateInputMap _inputDeactivator;
    private PauseMenuToggle _gamePauser;
    private StupidPauseClass _pauseMenuPauser;

    private void Awake()
    {
        _inputDeactivator = GetComponent<DeactivateInputMap>();
        _gamePauser = GetComponent<PauseMenuToggle>();
        _pauseMenuPauser = GetComponent<StupidPauseClass>();
    }

    public void TriggerAndSetDialogue(GameDialogue dialogue)
    {
        _dialogue = dialogue;
        TriggerTextInterlude();
    }

    [Button("Test trigger dialogue", enabledMode: EButtonEnableMode.Playmode)]
    private void TriggerTextInterlude()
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
