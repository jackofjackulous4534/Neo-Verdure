using NaughtyAttributes;
using UnityEngine;

public class NoTutorialTriggerDialogue : OnButtonTriggerDialogue
{
    [Required][SerializeField] ManditoryTutorial _mandTut;
    private void Start()
    {
        //Debug.Log(_mandTut.TutorialDone);
        if (_mandTut.TutorialDone)
        {
            TriggerDialogue();
            //Debug.Log("Tutorial was done");
        }
    }
}
