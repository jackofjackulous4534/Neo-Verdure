using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DoorScript : MonoBehaviour
{
    [SerializeField] float openSpeed = 2f;
    [SerializeField] float openDistanceX = 2f;
    [SerializeField] float openDistanceY = 2f;
    [SerializeField] bool opened;
    public bool locked;
    private Vector2 closedPosition;
    private Vector2 openPosition;
    private PlayerMovement player;

    public void Awake()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        openPosition = new Vector2(transform.position.x + openDistanceX, transform.position.y + openDistanceY);
        closedPosition = transform.position;
    }
    public void Update()
    {
        if (opened && !locked)
        {
            transform.position = Vector2.Lerp(transform.position, openPosition, openSpeed * Time.deltaTime);
        } else if (!opened || locked)
        {
            transform.position = Vector2.Lerp(transform.position, closedPosition, openSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out DoorOpener DO))
        {
            StartCoroutine(Open());
        }
    }

    IEnumerator Open()
    {
        opened = true;
        yield return new WaitForSeconds(3f);
        opened = false;
    }
}
