using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class NextScene : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent(out ChangeLevel changeL))
        {
            changeL.NextLevel();
        }
    }
}
