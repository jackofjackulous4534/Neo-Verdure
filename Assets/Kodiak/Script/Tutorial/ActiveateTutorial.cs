using UnityEngine;

public class ActiveateTutorial : MonoBehaviour
{
    [SerializeField] ManditoryTutorial tutorial;
    [SerializeField] GameObject tutorialScreen;

    void Start()
    {
        if (tutorial.TutorialDone)
        {
            tutorialScreen.SetActive(false);
        } else if (!tutorial.TutorialDone)
        {
            tutorialScreen.SetActive(true);
        }
    }
}
