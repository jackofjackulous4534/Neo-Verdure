using UnityEngine;

public class AutoEnableTutorial
{
    [RuntimeInitializeOnLoadMethod]
    public static void EnableTutorial()
    {
#if UNITY_EDITOR
        ManditoryTutorial MD = UnityEngine.Resources.Load<ManditoryTutorial>("ManditoryTutorial"); // SCREW U UNITYYYYYYYYYYYYY
        //MD.TutorialDone = false;
#endif
    }
}
