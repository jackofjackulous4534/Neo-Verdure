using NaughtyAttributes;
using UnityEngine;

public class OnButtonTriggerDialogue : MonoBehaviour
{
    [Required][SerializeField] GameDialogue _dialogue;
    [Required][SerializeField] StopGameplayForDialogue _dialogueManager;
    public void TriggerDialogue()
    {
        _dialogueManager.TriggerAndSetDialogue(_dialogue);
    }
}
