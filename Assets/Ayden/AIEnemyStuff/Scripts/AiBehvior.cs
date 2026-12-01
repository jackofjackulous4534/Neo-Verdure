using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;

[Serializable]
public class TempRayDescriber
{
    public float angleOffset = 0f;
    public float length = 5f;
}

[RequireComponent(typeof(Rigidbody2D))]
public class AiBehvior : MonoBehaviour
{
    public float walkSpeed;
    public float runSpeed;
    public GameObject player;

    [SerializeField] float _sightRange;
    [SerializeField] LayerMask _groundLayer;

    [SerializeField] List<TempRayDescriber> _leftChecks = new List<TempRayDescriber>();
    [SerializeField] List<TempRayDescriber> _rightChecks = new List<TempRayDescriber>();

    private AStarManager _AStar;
    private Rigidbody2D _rb;

    private enum state
    {
        Idle, ChaseDirect, ChasePathfind 
    }
    private state _currentState;

    private void Awake()
    {
        _AStar = FindAnyObjectByType<AStarManager>();
        _rb = GetComponent<Rigidbody2D>();
        _currentState = state.Idle;
    }

    private void MoveTowards(Vector3 targetPosition, float speed)
    {
        Vector2 Direction = targetPosition - transform.position;
        Direction = Direction.normalized * speed;
        _rb.linearVelocity = Direction;
    }
    private void Update()
    {
        CheckState();
        ExecuteState();
    }

    private void CheckState()
    {
        if (_currentState == state.Idle)
        {
            if ((player.transform.position - transform.position).magnitude < _sightRange)
            {
                _currentState = state.ChaseDirect;
                return;
            }
        }
        else if (_currentState == state.ChaseDirect)
        {
            if ((player.transform.position - transform.position).magnitude > _sightRange)
            {
                _currentState = state.Idle;
                return;
            }
            RaycastHit2D hitData = Physics2D.Linecast(transform.position, player.transform.position, _groundLayer);
            if (hitData)
            {
                _currentState = state.ChasePathfind;
            }
        }
        else if (_currentState == state.ChasePathfind)
        {
            if ((player.transform.position - transform.position).magnitude > _sightRange)
            {
                _currentState = state.Idle;
                return;
            }
            RaycastHit2D hitData = Physics2D.Linecast(transform.position, player.transform.position, _groundLayer);
            if (!hitData)
            {
                _currentState = state.ChaseDirect; 
            }
        }
    }

    private void ExecuteState()
    {
        if (_currentState == state.Idle)
        {
            _rb.linearVelocity = Vector2.zero;
        }
        else if (_currentState == state.ChaseDirect)
        {
            MoveTowards(player.transform.position, runSpeed);
        }
        else if (_currentState == state.ChasePathfind)
        {
            List<Vector3> pathPoints = _AStar.GetPath(transform.position, player.transform.position);
            if (pathPoints == null)
            {
                return;
            }
            if ((pathPoints[0] - transform.position).magnitude < 1.1f)
            {
                pathPoints.RemoveAt(0);
            }
            MoveTowards(pathPoints[0], runSpeed);
        }
    }

    [SerializeField] bool _debug = true;
    [SerializeField] float _angle = 1f;

    [SerializeField] Transform pos1;
    private void OnDrawGizmos()
    {
        if (!_debug)
        {
            return;
        }
        Gizmos.color = Color.rebeccaPurple;
        Gizmos.DrawWireSphere(transform.position, _sightRange);

        _angle = Vector3.SignedAngle(transform.right, (pos1.position - transform.position), -transform.right);

        Gizmos.color = Color.tomato;
        Gizmos.DrawLine(transform.position, pos1.position);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + CustomUtilities.GetVectorByAngleAndDistance(5, _angle));
        foreach (TempRayDescriber rayinfo in _rightChecks)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + CustomUtilities.GetVectorByAngleAndDistance(rayinfo.length, _angle + rayinfo.angleOffset));
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + CustomUtilities.GetVectorByAngleAndDistance(rayinfo.length, _angle - rayinfo.angleOffset));
        }

    }
}
