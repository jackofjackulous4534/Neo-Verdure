using System.Collections;
using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] AudioClip _attackSound;
    [SerializeField] SpriteRenderer[] _attackVisuals;
    [SerializeField] float attackTime = 0.15f;
    [SerializeField] float coolDownDuration = 0.2f;
    public float damage;
    private float startCooldownTime;
    private bool isAttacking;

    [SerializeField] HitBox attackBox;

    IEnumerator ActivateHitBox()
    {
        isAttacking = true;
        attackBox.StartAttack(damage);
        foreach (var rnd in _attackVisuals)
        {
            rnd.enabled = true;
        }
        yield return new WaitForSeconds(attackTime);
        attackBox.EndAttack();
        startCooldownTime = Time.time;
        foreach (var rnd in _attackVisuals)
        {
            rnd.enabled = false;
        }
        isAttacking = false;
    }

    public void Hit()
    {
        if (CustomUtilities.HasTimeElapsed(startCooldownTime, coolDownDuration) && !isAttacking)
        {
            Debug.Log(_attackSound);
            SoundManager.Instance.PlaySFX(_attackSound, transform.position);
            StartCoroutine(ActivateHitBox());
        }
    }
}
