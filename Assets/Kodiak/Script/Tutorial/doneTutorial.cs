using UnityEngine;

public class doneTutorial : MonoBehaviour
{
    [SerializeField] ManditoryTutorial tutorial;
    public void FinishTutorial()
    {
        tutorial.TutorialDone = true;
    }
}
