using UnityEngine;

public class PauseMenuToggle : MonoBehaviour
{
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
    public void Toggle()
    {
        if (Toggled)
        {
            Toggled = false;
            GameManager.Instance.PlayGame();
        }
        else
        {
            Toggled = true;
            GameManager.Instance.PauseGame();
        }
    }
}
