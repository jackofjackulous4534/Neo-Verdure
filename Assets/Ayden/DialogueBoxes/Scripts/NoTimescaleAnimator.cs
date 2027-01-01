using UnityEngine;

[RequireComponent(typeof(Animator))]
public class NoTimescaleAnimator : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Animator>().updateMode = AnimatorUpdateMode.UnscaledTime;
    }
}
