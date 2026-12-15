using UnityEngine;

public class MenuOpener : MonoBehaviour
{
    [SerializeField] GameObject menu;
    [SerializeField] bool toggled;

    public void ToggleActive()
    {
        toggled = !toggled;
        menu.SetActive(toggled);
    }
}
