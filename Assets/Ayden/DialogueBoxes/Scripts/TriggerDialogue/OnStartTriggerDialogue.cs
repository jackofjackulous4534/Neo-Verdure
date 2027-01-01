using UnityEngine;
using NaughtyAttributes;

public class OnStartTriggerDialogue : MonoBehaviour
{
    [Required][SerializeField] GameDialogue _dialogue;
    [Required][SerializeField] StopGameplayForDialogue _dialogueManager;
    private void Start()
    {
        _dialogueManager.TriggerAndSetDialogue(_dialogue);
    }
}
