using System.Collections;
using UnityEngine;

public class HealSpot : MonoBehaviour
{
    private HealthTracker healthT;
    [SerializeField] bool healing;
    [SerializeField] float StartTime;
    [SerializeField] float healAmountPerSecond;
    [SerializeField] float multi;
    [SerializeField] float multiCurrentTime;
    [SerializeField] float multiMaxTime;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out HealthTracker HT))
        {
            healthT = HT;
            StartCoroutine(Heal());
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out HealthTracker HT))
        {
            healing = false;
        }
    }

    IEnumerator Heal()
    {
        yield return new WaitForSeconds(StartTime);
        healing = true;

    }
    void Update()
    {
        if (healthT != null)
        {
            if (healthT.Health < healthT.MaxHealth)
            {
                if (healing)
                {
                    if (multiCurrentTime < multiMaxTime)
                    {
                        multiCurrentTime += Time.deltaTime;
                        multi += 0.001f;
                    }
                    healthT.Heal((healAmountPerSecond * multi) * Time.deltaTime);
                }
            }
            else
            {
                healing = false;
            }
        }
    }
}
