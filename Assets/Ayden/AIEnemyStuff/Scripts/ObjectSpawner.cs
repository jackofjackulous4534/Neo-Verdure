using UnityEngine;
using System.Collections.Generic;

public class ObjectSpawner<T> : MonoBehaviour where T : Component
{
    [SerializeField] T _objectToSpawn;
    private void Awake()
    {
        ServiceLocator.AddService(this);
    }
    public void SpawnObject()
    {
        if (!_objectToSpawn)
        {
            Debug.LogError("No object given to spawn");
            return;
        }
        Instantiate(_objectToSpawn, transform.position, transform.rotation);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.brown;
        float size = 0.25f;
        Gizmos.DrawWireSphere(transform.position, size);
    }
}
