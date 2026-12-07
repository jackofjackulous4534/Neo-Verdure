using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ShowUpgradeTitle : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(ShowTitle());
    }
    public IEnumerator ShowTitle()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
