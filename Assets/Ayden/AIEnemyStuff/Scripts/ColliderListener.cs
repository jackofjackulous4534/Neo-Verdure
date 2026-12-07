using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ColliderListener : MonoBehaviour
{
    public event Action<Collision2D> ColliderEnter;
    public event Action<Collider2D> TriggerEnter;
    public event Action<Collision2D> ColliderStay;
    public event Action<Collider2D> TriggerStay;
    public event Action<Collision2D> ColliderExit;
    public event Action<Collider2D> TriggerExit;

    private void OnCollisionEnter2D(Collision2D collision) => ColliderEnter?.Invoke(collision);
    private void OnTriggerEnter2D(Collider2D collision) => TriggerEnter?.Invoke(collision);
    private void OnCollisionStay2D(Collision2D collision) => ColliderStay?.Invoke(collision);
    private void OnTriggerStay2D(Collider2D collision) => TriggerStay?.Invoke(collision);
    private void OnCollisionExit2D(Collision2D collision) => ColliderExit?.Invoke(collision);
    private void OnTriggerExit2D(Collider2D collision) => TriggerExit?.Invoke(collision);
}
