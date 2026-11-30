using UnityEngine;

public class TestSounds : MonoBehaviour
{
    [SerializeField] AudioClip _TestSound;

    public void Start()
    {
        SoundManager.Instance.PlaySFX(_TestSound, transform.position);
    }
}
