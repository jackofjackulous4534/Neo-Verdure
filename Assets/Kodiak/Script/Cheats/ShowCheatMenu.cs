using UnityEngine;
using UnityEngine.InputSystem;

public class ShowCheatMenu : MonoBehaviour
{
    [SerializeField] GameObject cheatScreen;
    [SerializeField] bool isActive;
    public void ToggleActive(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            if (isActive)
            {
                isActive = false;
                cheatScreen.SetActive(false);
            }
            else
            {
                isActive = true;
                cheatScreen.SetActive(true);
            }
        }
    }
}
