using NaughtyAttributes;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class OnEnterTiggerDialogue : MonoBehaviour
{
    [Required][SerializeField] GameDialogue _dialogue;
    [Required][SerializeField] StopGameplayForDialogue _dialogueManager;

    private bool _hasBeenTriggered = false;
    private void TriggerDialogue()
    {
        if (_hasBeenTriggered) return;
        _hasBeenTriggered = true;
        _dialogueManager.TriggerAndSetDialogue(_dialogue);
    }

    public void OnTriggerEnter2D(Collider2D collision) => TriggerDialogue();
    public void OnCollisionEnter2D(Collision2D collision) => TriggerDialogue();
}
