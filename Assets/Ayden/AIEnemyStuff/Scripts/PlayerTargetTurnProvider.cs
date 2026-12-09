using UnityEngine;

public class PlayerTargetTurnProvider : MonoBehaviour
{
    [SerializeField] OrbitAnchorAndAimAtTarget[] _orbiters;
    [SerializeField] float _range = 10f;

    [Header("Optional, see tooltip for details.")]
    [Tooltip("If left blank the player object needs a PlayerServiceUploader attached.")]
    [SerializeField] GameObject _player;

    private void Start()
    {
        if (_player) return; // Only search for player if no player is added by defualt.
        if (ServiceLocator.GetService(out PlayerServiceUploader player)) _player = player.gameObject;
        else Debug.LogError("No Player found.");
    }

    private void Update()
    {
        if (Vector3.Distance(transform.position, _player.transform.position) > _range)
        {
            foreach (var orb in _orbiters) orb.targetTransform = null;
        }
        else
        {
            foreach (var orb in _orbiters) orb.targetTransform = _player.transform;
        }
    }
}
