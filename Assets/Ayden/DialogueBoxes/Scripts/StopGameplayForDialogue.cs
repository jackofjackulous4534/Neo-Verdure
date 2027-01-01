using NaughtyAttributes;
using UnityEngine;

public class StopGameplayForDialogue : MonoBehaviour
{
    [Required][SerializeField] TextBox _dialogueBox;
    [Required][SerializeField] GameDialogue _dialogue;
    [Required][SerializeField] DeactivateInputMap _gamePauser;

    [Button(enabledMode: EButtonEnableMode.Playmode)]
    private void TriggerText()
    {
        _gamePauser.ChangeInputMapEnable(false);
        _dialogueBox.SetupTextBox(_dialogue);
    }
}
