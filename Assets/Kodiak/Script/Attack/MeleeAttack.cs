using System.Collections;
using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] AudioClip _attackSound;
    [SerializeField] SpriteRenderer[] _attackVisuals;
    [SerializeField] float attackTime = 0.15f;
    [SerializeField] float coolDownDuration = 0.2f;
    public float damage = 1;
    private float startCooldownTime;
    private bool isAttacking;

    [SerializeField] HitBox attackBox;
    [SerializeField] playerStats playerStats;
    [SerializeField] DefaultStats defaultStats;

    void Awake()
    {
        Save();
        Load();
    }
    public void ResetStats()
    {
        if (defaultStats != null)
        {
            damage = playerStats.damage;
        }
    }
    public void Load()
    {
        if (playerStats != null)
        {
            damage = playerStats.damage;
        }
    }
    public void Save()
    {
        playerStats.damage = damage;
    }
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
            SoundManager.Instance.PlaySFX(_attackSound, transform.position);
            StartCoroutine(ActivateHitBox());
        }
    }
}
