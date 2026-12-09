using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] GameObject _objectToSpawn;
    private void Awake()
    {
        ServiceLocator.AddService(this);
    }
    public void SpawnObject()
    {
        Instantiate(_objectToSpawn, transform.position, transform.rotation);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.brown;
        float size = 0.25f;
        Gizmos.DrawWireSphere(transform.position, size);
    }
}
