using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SingleDamageHurtBox : MonoBehaviour, IHasTeam, IHurtBox
{
    public PlayerTeams PlayerTeam { get { return _playerTeam; } }
    [SerializeField] PlayerTeams _playerTeam = PlayerTeams.None;

    [SerializeField] HealthTracker _healthTracker;
    public void Damage(float _)
    {
        _healthTracker.TakeDamage(1f);
    }
}
