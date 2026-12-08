using UnityEngine;

public class HideScreen : MonoBehaviour
{
    [SerializeField] GameObject target;

    public void Hide()
    {
        target.SetActive(false);
    }
    public void Show()
    {
        target.SetActive(true);
    }
}
