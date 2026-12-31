using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Linq;

[RequireComponent(typeof(Collider2D))]
public class HitBox : MonoBehaviour, IHasTeam
{
    public PlayerTeams PlayerTeam { get { return _playerTeam; } }
    [SerializeField] PlayerTeams _playerTeam = PlayerTeams.None;

    private float _damage = 1f;
    private HashSet<IHurtBox> _hurtBoxesInField = new HashSet<IHurtBox>();
    private HashSet<IHurtBox> _hurtBoxesHit = new HashSet<IHurtBox>();
    private bool _isAttacking = false;

    void HandleCollisionEnter(Collider2D otherCollider)
    {
        if (otherCollider.TryGetComponent<IHurtBox>(out IHurtBox hb))
        {
            _hurtBoxesInField.Add(hb);
            if (_isAttacking && !_hurtBoxesHit.Contains(hb)) 
            {
                DamageHurtBox(hb);
            }
        }
    }
    void HandleCollisionExit(Collider2D otherCollider)
    {
        if (otherCollider.TryGetComponent<HurtBox>(out HurtBox hb))
        {
            _hurtBoxesInField.Remove(hb);
        }
    }
    public void OnTriggerEnter2D(Collider2D collision) => HandleCollisionEnter(collision);
    public void OnCollisionEnter2D(Collision2D collision) => HandleCollisionEnter(collision.collider);
    public void OnTriggerExit2D(Collider2D collision) => HandleCollisionExit(collision);
    public void OnCollisionExit2D(Collision2D collision) => HandleCollisionExit(collision.collider);

    public void StartAttack(float damage)
    {
        _damage = damage;
        foreach (IHurtBox hb in _hurtBoxesInField.ToList()) //BANDAID FIX LOL
        {
            DamageHurtBox(hb);
        }
        _isAttacking = true;
    }
    public void EndAttack()
    {
        _hurtBoxesHit.Clear();
        _isAttacking = false;
    }

    private void DamageHurtBox(IHurtBox hurtBox)
    {
        if (hurtBox is IHasTeam hbt)
        {
            if (PlayerTeam == hbt.PlayerTeam && PlayerTeam != PlayerTeams.None && hbt.PlayerTeam != PlayerTeams.None)
            {
                return;
            }
        }
        
        hurtBox.Damage(_damage);
        _hurtBoxesHit.Add(hurtBox);
    }
}
