using System.Collections;
using UnityEngine;

public class HealSpot : MonoBehaviour
{
    private HealthTracker healthT;
    [SerializeField] bool healing;
    [SerializeField] float StartTime;
    [SerializeField] float healAmount;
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
                    healthT.Health += healAmount * Time.deltaTime;
                }
            }
            else
            {
                healing = false;
            }
        }
    }
}
