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
            healthT = HB.GetComponent<HealthTracker>();
            StartCoroutine(StartHealing());
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out HealthTracker HB) && collision.CompareTag("Player"))
        {
            healthT = null;
            _canHeal = false;
        }
    }

    IEnumerator StartHealing()
    {
        yield return new WaitForSeconds(StartTime);
        multi = 0;
        multiCurrentTime = 0;
        _canHeal = true;
        yield return null;
    }

    void Update()
    {
        if (healthT != null && _canHeal)
        {
            if (multiCurrentTime < multiMaxTime)
            {
                multiCurrentTime += Time.deltaTime;
                multi += 0.005f;
            }
            healthT.Heal(healAmountPerSecond * multi * Time.deltaTime);
        }
    }
}
