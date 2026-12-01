using System.ComponentModel.Design.Serialization;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float _speed;
    [SerializeField] float _rotationSpeed;
    [SerializeField] float _obstacleCheckCircle;
    [SerializeField] float _checkDistance;
    [SerializeField] LayerMask _obstacleLayerMask;

    private Rigidbody2D _rigidbody;
    private PlayerAwareness _playerAwareness;
    private Vector2 _targetDirection;
    private float _directionCooldown;
    private RaycastHit2D[] _obstacleCollision = new RaycastHit2D[10];
    private float _avoidanceCooldown;
    private Vector2 _avoidanceTargetDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _playerAwareness = GetComponent<PlayerAwareness>();
        _targetDirection = transform.up;
    }

    void FixedUpdate()
    {
        UpdateTargetDirection();
        rotateTowardsTarget();
        SetVelocity();
    }

    private void UpdateTargetDirection()
    {
         if (_playerAwareness.AwareOfPlayer)
         {
             _targetDirection = _playerAwareness.DirectionToPlayer;
         }

        RandomDirection();
        PlayerTargetting();
        HandleObstacles();
    }

    public void RandomDirection()
    {
        _directionCooldown -= Time.deltaTime;

        if (_directionCooldown <= 0)
        {
            float angleChange = Random.Range(-90f, 90f);
            Quaternion rotation = Quaternion.AngleAxis(angleChange, transform.forward);
            _targetDirection = rotation * _targetDirection;

            _directionCooldown = Random.Range(1f, 5f);
        }
    }

    private void HandleObstacles()
    {
        _avoidanceCooldown -= Time.deltaTime;

        var contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(_obstacleLayerMask);
        int numberOfCollisions = Physics2D.CircleCast(
            transform.position, 
            _obstacleCheckCircle, 
            transform.up, 
            contactFilter, 
            _obstacleCollision, 
            _checkDistance);
        for (int index = 0; index < numberOfCollisions; index++)
        {
            var obstacleCollisions = _obstacleCollision[index];

            if (obstacleCollisions.collider.gameObject == gameObject)
            {
                continue;
            }

            if (_avoidanceCooldown <= 0)
            {
                _avoidanceTargetDirection = obstacleCollisions.normal;
                _avoidanceCooldown = 0.5f;
            }

            var targetRotation = Quaternion.LookRotation(transform.forward, _avoidanceTargetDirection);
            var rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);

            _targetDirection = rotation * Vector2.up;
            _targetDirection = obstacleCollisions.normal;
            break;
        }
    }

    private void PlayerTargetting()
    {

    }
    private void rotateTowardsTarget()
    {
        Quaternion targetRotation = Quaternion.LookRotation(transform.forward, _targetDirection);
        Quaternion rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);

        _rigidbody.SetRotation(rotation);
    }

    private void SetVelocity()
    {
        _rigidbody.linearVelocity = transform.up * _speed; 
    }

}
