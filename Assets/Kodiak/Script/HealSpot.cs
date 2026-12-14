using System.Collections;
using UnityEngine;

public class HealSpot : MonoBehaviour
{
    private HealthTracker healthT;
    [SerializeField] float StartTime;
    private bool _canHeal;
    [SerializeField] float healAmountPerSecond;
    [SerializeField] float multi;
    [SerializeField] float multiCurrentTime;
    [SerializeField] float multiMaxTime;
    [SerializeField] AudioClip healingSound;
    [SerializeField] AudioClip fullHeathSound;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out HealthTracker HB) && collision.CompareTag("Player"))
        {
            HB = GetComponent<HealthTracker>();
        }
    }

    IEnumerator StartHealing()
    {
        yield return new WaitForSeconds(StartTime);
        _canHeal = true;
        yield return null;
    }
}
