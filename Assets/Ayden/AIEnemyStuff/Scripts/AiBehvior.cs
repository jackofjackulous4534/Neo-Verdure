using UnityEngine;
using System.Collections.Generic;
using System;

[RequireComponent(typeof(Rigidbody2D))]
public class AiBehvior : MonoBehaviour
{
    [Serializable]
    private class RayCastSetup
    {
        public Vector2 position = Vector2.zero;
        public float angle = 0f;
        public float length = 5f;
    }

    public float walkSpeed;
    public float runSpeed;
    public GameObject player;

    [SerializeField] float _sightRange;
    [SerializeField] LayerMask _groundLayer;

    [SerializeField] List<RayCastSetup> _terrainRayChecks = new List<RayCastSetup>();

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

    private void CheckForTerrain()
    {
        foreach (RayCastSetup rayinfo in _terrainRayChecks)
        {
            //RaycastHit2D hitData = Physics2D.Raycast(transform.position,rayinfo.)
        }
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

    [Header("Debug Gizmo Options")]
    [SerializeField] bool _debug = true;
    [SerializeField] bool _drawSightRange = true;
    [SerializeField] bool _drawRayChecks = true;
    [SerializeField] float _debugAngle = 1f;
    [SerializeField] Transform pos1;
    private void OnDrawGizmos()
    {
        if (!_debug)
        {
            return;
        }
        if (_drawSightRange) {
            Gizmos.color = Color.rebeccaPurple;
            Gizmos.DrawWireSphere(transform.position, _sightRange);
        }
        if (_drawRayChecks)
        {
            _debugAngle = Vector3.SignedAngle(transform.right, (pos1.position - transform.position), transform.forward);

            Gizmos.color = Color.tomato;
            Gizmos.DrawLine(transform.position, pos1.position);
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + CustomUtilities.GetVectorByAngleAndDistance(5, _debugAngle));
            foreach (RayCastSetup rayinfo in _terrainRayChecks)
            {
                Gizmos.color = Color.green; // Left
                Vector3 finalPos = (transform.position + (Vector3)rayinfo.position) + CustomUtilities.GetVectorByAngleAndDistance(rayinfo.length, _debugAngle + rayinfo.angle);
                Gizmos.DrawLine(transform.position + (Vector3)rayinfo.position, finalPos);

                Gizmos.color = Color.blue; // Right
                finalPos = (transform.position + (Vector3)rayinfo.position) + CustomUtilities.GetVectorByAngleAndDistance(rayinfo.length, _debugAngle - rayinfo.angle);
                Gizmos.DrawLine(transform.position + (Vector3)rayinfo.position, finalPos);

            }
        }
    }
}
