using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MeleeAttack))]
public class AIMelee : MonoBehaviour, IHasTeam
{
    [Header("Colliders")]
    [SerializeField] OrbitAnchorAndAimAtTarget _aimingAttackBox;
    [Tooltip("Expects this to be a trigger area.")]
    [SerializeField] ColliderListener _startAttackTrigger;

    [Header("Stats")]
    [SerializeField] float _attackDelay = 0.2f;

    public PlayerTeams PlayerTeam { get { return _playerTeam; } }
    [SerializeField] PlayerTeams _playerTeam = PlayerTeams.Enemy;

    [Header("Optional, see tooltip for details.")]
    [Tooltip("If left blank the player object needs a PlayerServiceUploader attached.")]
    [SerializeField] Transform _player;

    private MeleeAttack _melee;

    private void Awake()
    {
        _melee = GetComponent<MeleeAttack>();
    }
    private void Start()
    {
        if (_player) return; // Only search for player if no player is added by defualt.
        if (ServiceLocator.GetService(out PlayerServiceUploader player)) _player = player.transform;
        else Debug.LogError("No Player found.");

        if (_aimingAttackBox) _aimingAttackBox.targetTransform = _player;
        _startAttackTrigger.TriggerStay += CheckIfAttack;
    }
    void CheckIfAttack(Collider2D C)
    {
        if (C.TryGetComponent(out HurtBox hb))
        {
            if (PlayerTeam == hb.PlayerTeam && PlayerTeam != PlayerTeams.None && hb.PlayerTeam != PlayerTeams.None)
            {
                return;
            }
            StartCoroutine(StartAttack());
        }
    }
    IEnumerator StartAttack()
    {
        yield return new WaitForSeconds(_attackDelay);
        _melee.Hit();
    }
}
