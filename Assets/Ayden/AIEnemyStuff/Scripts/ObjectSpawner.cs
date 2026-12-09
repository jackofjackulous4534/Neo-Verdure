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

}
