using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(HealthTracker))]
public class FlashOnDamaged : MonoBehaviour
{
    private SpriteRenderer _rnd;
    private HealthTracker _ht;

    private void Awake()
    {
        _rnd = GetComponent<SpriteRenderer>();
        _ht = GetComponent<HealthTracker>();
        _ht.HealthChanged += (float val) => { StartCoroutine(Flash()); };
    }

    IEnumerator Flash()
    {
        _rnd.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        _rnd.color = Color.white;
    }
}
