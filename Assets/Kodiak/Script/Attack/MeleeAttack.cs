using System.Collections;
using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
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
        yield return new WaitForSeconds(attackTime);
        attackBox.EndAttack();
        startCooldownTime = Time.time;
        isAttacking = false;
    }

    public void Hit()
    {
        if (CustomUtilities.HasTimeElapsed(startCooldownTime, coolDownDuration) && !isAttacking)
        {
            StartCoroutine(ActivateHitBox());
        }
    }
}
