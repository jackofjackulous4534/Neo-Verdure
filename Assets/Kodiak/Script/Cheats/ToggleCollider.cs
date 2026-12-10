using TMPro;
using UnityEngine;

public class ToggleCollider : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [Header("Optional, see tooltip for details.")]
    [Tooltip("If left blank the player object needs a PlayerServiceUploader attached.")]
    [SerializeField] BoxCollider2D playerCollider;

    void Start()
    {
        if (playerCollider) return; // Only search for player if no player is added by defualt.
        if (ServiceLocator.GetService(out PlayerServiceUploader player))
        {
            if (player.gameObject.TryGetComponent(out BoxCollider2D BC)) playerCollider = BC;
            else Debug.LogError("Player doesn't have ChangeStats component.");
        }
        else Debug.LogError("No Player found.");
    }

    public void ToggleActive()
    {
        if (playerCollider.enabled)
        {
            text.text = "Active";
        } else
        {
            text.text = "InActive";
        }
        playerCollider.enabled = !playerCollider.enabled;
    }
}
