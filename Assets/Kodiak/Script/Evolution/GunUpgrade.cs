using UnityEngine;

public class GunUpgrade : MonoBehaviour
{
    [SerializeField] GameObject Gun;
    [SerializeField] AudioClip _pickUp;
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerMovement Player))
        {
            SoundManager.Instance.PlaySFX(_pickUp, transform.position);
            Instantiate(Gun, new Vector2(transform.position.x, transform.position.y + 2f), transform.rotation);
            Destroy(gameObject);
        }
    }
}
