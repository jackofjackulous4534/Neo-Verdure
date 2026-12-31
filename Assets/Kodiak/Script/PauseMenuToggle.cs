using Unity.VisualScripting;
using UnityEngine;

public class PauseMenuToggle : MonoBehaviour
{
    [DoNotSerialize]
    public bool Toggled;
    public void Resume()
    {
        if (Toggled)
        {
            Toggled = false;
            GameManager.Instance.PlayGame();
            
        }
    }
    public void Pause()
    {
        if (!Toggled)
        {
            Toggled = true;
            GameManager.Instance.PauseGame();
        }
    }
}
