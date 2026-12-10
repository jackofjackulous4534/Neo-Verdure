using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(OrbitAnchorAndAimAtTarget))]
[RequireComponent(typeof(Collider2D))]
public class OverrideKey : MonoBehaviour
{
    [Header("Optional, see tooltips for details.")]
    [Tooltip("If left blank the door object needs a DoorServiceUploader attached.")]
    [SerializeField] DoorScript _door;

    private PlayerMovement _player;
    private OrbitAnchorAndAimAtTarget _orbit;
    private bool _pickedUpFirstTime = true;
    private bool _pickedUp;

    void Awake()
    {
        _orbit = GetComponent<OrbitAnchorAndAimAtTarget>();
        _orbit.enabled = false;
    }
    private void Start()
    {
        if (!_door)
        {
            if (ServiceLocator.GetService(out DoorScript door)) _door = door;
            else Debug.LogError("No Door found or given.");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_pickedUpFirstTime) return; // Only do this stuff on first pickup.
        if (collision.TryGetComponent(out PlayerMovement pm))
        {
            _player = pm;
            _pickedUp = true;
            _pickedUpFirstTime = false;

            List<EnemySpawner> spawners = ServiceLocator.GetAllServices<EnemySpawner>();
            Debug.Log(spawners.Count);
            foreach (var spawner in spawners)
            {
                if (!spawner)
                {
                    Debug.LogAssertion("WTF WHY SPAWNER NULL??");
                    continue;
                }
                spawner.SpawnObject();
            }

            _orbit.orbitAnchorTransform = _player.transform;
            _orbit.enabled = true;
            _player.slowed = true;
        }
    }

    void Update()
    {
        if (!_pickedUp) return; // Guard statment
        if (!_door) // Existence Check
        {
            Debug.LogError("No door given to override key.");
            return;
        }
        if (!(Vector2.Distance(_player.transform.position, _door.transform.position) <= 3f)) return; // Guard statment
        
        _door.locked = false;
        Destroy(gameObject);
    }
}
