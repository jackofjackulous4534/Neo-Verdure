using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEngine.UI.Image;

[RequireComponent(typeof(Rigidbody2D))]
public class AiBehvior : MonoBehaviour
{
    [Serializable]
    private class RayCastSetup
    {
        //public Vector2 position = Vector2.zero;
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

    private Vector3 CorrectMoveForTerrain(Vector3 moveTargetPos)
    {
        moveTargetPos = moveTargetPos.normalized;

        bool hasLeftHit = false;
        bool hasRightHit = false;
        foreach (RayCastSetup rayinfo in _terrainRayChecks)
        {
            //Left
            Debug.DrawRay(transform.position, CustomUtilities.RotateVec2ByDegrees(moveTargetPos, rayinfo.angle) * rayinfo.length, Color.blue);
            RaycastHit2D leftHitData = Physics2D.Raycast(transform.position, CustomUtilities.RotateVec2ByDegrees(moveTargetPos, 90f), rayinfo.length, _groundLayer);
            Debug.Log("LEFT: ");
            Debug.Log(CustomUtilities.RotateVec2ByDegrees(moveTargetPos, 90f));
            Debug.Log(rayinfo.length);

            if (leftHitData) Debug.Log("LEFT HIT");

            //Right
            Debug.DrawRay(transform.position, CustomUtilities.RotateVec2ByDegrees(moveTargetPos, -rayinfo.angle) * rayinfo.length, Color.green);
            RaycastHit2D rightHitData = Physics2D.Raycast(transform.position, CustomUtilities.RotateVec2ByDegrees(moveTargetPos, -90f), rayinfo.length, _groundLayer);
            Debug.Log("RIGHT: ");
            Debug.Log(CustomUtilities.RotateVec2ByDegrees(moveTargetPos, -90f));
            Debug.Log(rayinfo.length); 
            if (leftHitData) Debug.Log("RIGHT HIT");
        }
        //if (hasLeftHit && hasRightHit) Debug.Log("BOTH??");
        if (hasLeftHit && !hasRightHit)
        {
            //Debug.Log("only left");
            moveTargetPos = CustomUtilities.RotateVec2ByDegrees(moveTargetPos, -90f);
        }
        if (hasRightHit && !hasLeftHit)
        {
            //Debug.Log("only right");
            moveTargetPos = CustomUtilities.RotateVec2ByDegrees(moveTargetPos, 90f);
        }
        return moveTargetPos;
    }

    private void MoveTowards(Vector3 targetPosition, float speed)
    {
        Vector2 direction = targetPosition - transform.position;
        direction = CorrectMoveForTerrain(direction.normalized) * speed;
        _rb.linearVelocity = direction;
    }
    private void Update() // Blue = Left, Green = Right
    {
        //CheckState();
        //ExecuteState();


        Vector2 direction = _testTarget.position - transform.position;
        
        //Debug.DrawRay(transform.position, CustomUtilities.RotateVec2ByDegrees(direction.normalized, 30f), Color.blue);
        Debug.DrawRay(transform.position, CustomUtilities.RotateVec2ByDegrees(direction.normalized, 0f) * 10f, Color.red);
        //Debug.DrawRay(transform.position, CustomUtilities.RotateVec2ByDegrees(direction.normalized, -30f), Color.green);
        
        direction = CorrectMoveForTerrain(direction.normalized) * 1f;
        //_rb.linearVelocity = Direction;
        Debug.DrawLine(transform.position, _testTarget.position, Color.white);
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
    [SerializeField] Transform _testTarget;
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
    }
}
