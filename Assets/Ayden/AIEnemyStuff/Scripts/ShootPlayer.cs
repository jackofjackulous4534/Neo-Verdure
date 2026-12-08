using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AIGun))]
public class ShootPlayer : MonoBehaviour
{
    [Header("")]
    [SerializeField] LayerMask _terrainLayer;
    [SerializeField] float _shootRange = 9.5f;

    [SerializeField] OrbitAnchorAndAimAtTarget _gunMuzzle;

    [Header("Optional, see tooltip for details.")]
    [Tooltip("If left blank the player object needs a PlayerServiceUploader attached.")]
    [SerializeField] Transform _player;

    [Header("Helper Functions")]
    [SerializeField] bool _drawShootRangeAlways = false;
    [SerializeField] bool _drawShootRangeWhileSelected = true;

    private AIGun _gunScript;

    private void Awake()
    {
        _gunScript = GetComponent<AIGun>();
    }
    private void Start()
    {
        if (_player) return; // Only search for player if no player is added by defualt.
        if (ServiceLocator.GetService(out PlayerServiceUploader player)) _player = player.transform;
        else Debug.LogError("No Player found.");

        _gunMuzzle.targetTransform = _player;
    }
    public void Update()
    {
        float playerDistance = Vector2.Distance(transform.position, _player.position);
        if (playerDistance <= _shootRange)
        {
            //Debug.Log("Shooting player");
            if (Physics2D.Linecast(transform.position, _player.position, _terrainLayer)) return;
            StartCoroutine(_gunScript.ShootBullet());
        }
    }

    void DebugDrawShootRange()
    {
        Gizmos.color = Color.indianRed;
        Gizmos.DrawWireSphere(transform.position, _shootRange);
    }
    private void OnDrawGizmos()
    {
        if (_drawShootRangeAlways) DebugDrawShootRange();
    }
    private void OnDrawGizmosSelected()
    {
        if (_drawShootRangeWhileSelected) DebugDrawShootRange();
    }
}
