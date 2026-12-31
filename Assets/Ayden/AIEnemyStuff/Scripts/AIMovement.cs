using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

[RequireComponent(typeof(Rigidbody2D))]
public class AIMovement : MonoBehaviour
{
    [Serializable]
    private class RayCastSetup
    {
        //public Vector2 position = Vector2.zero;
        public float angle = 0f;
        public float length = 5f;
    }

    [Header("Setup Vars")]
    [SerializeField] float _runSpeed;
    [SerializeField] float _sightRange;

    [Header("Terrain Avoidence")]
    [SerializeField] LayerMask _groundLayer;
    [SerializeField] List<RayCastSetup> _terrainRayChecks = new List<RayCastSetup>();

    [Header("Animation")]
    [SerializeField] EnemyAnimator _enemyAnimator;

    [Header("Helper Options")]
    [SerializeField] bool _drawSightRangeAllways = false;
    [SerializeField] bool _drawSightRangeWhileSelected = true;
    [Space(8f)]
    [SerializeField] bool _drawTerrainAvoidenceWhileRunning = false;

    [Header("Optional, see tooltip for details.")]
    [Tooltip("If left blank the player object needs a PlayerServiceUploader attached.")]
    [SerializeField] GameObject _player;

    private AStarManager _AStar;
    private Rigidbody2D _rb;
    private enum state
    {
        Idle, ChaseDirect, ChasePathfind 
    }
    private state _currentState = state.Idle;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (TryGetComponent(out EnemyAnimator ea)) _enemyAnimator = ea;
    }
    private void Start()
    {
        if (ServiceLocator.GetService(out AStarManager AStar)) _AStar = AStar;
        else Debug.LogError("No AStarManager found.");
        if (_player) return; // Only search for player if no player is added by defualt.
        if (ServiceLocator.GetService(out PlayerServiceUploader player)) _player = player.gameObject;
        else Debug.LogError("No Player found.");
    }
    private void FixedUpdate()
    {
        Profiler.BeginSample("Enemy Checking State");
        CheckState();
        Profiler.EndSample();
        Profiler.BeginSample("Enemy Executing State");
        ExecuteState();
        Profiler.EndSample();
        // Profit();
    }
    private void CheckState()
    {
        if (_currentState == state.Idle)
        {
            if ((_player.transform.position - transform.position).magnitude < _sightRange)
            {
                _currentState = state.ChaseDirect;
                return;
            }
        }

        else if (_currentState == state.ChaseDirect)
        {
            if ((_player.transform.position - transform.position).magnitude > _sightRange)
            {
                _currentState = state.Idle;
                return;
            }
            RaycastHit2D hitData = Physics2D.Linecast(transform.position, _player.transform.position, _groundLayer);
            if (hitData)
            {
                _currentState = state.ChasePathfind;
            }
        }

        else if (_currentState == state.ChasePathfind)
        {
            if ((_player.transform.position - transform.position).magnitude > _sightRange)
            {
                _currentState = state.Idle;
                return;
            }
            RaycastHit2D hitData = Physics2D.Linecast(transform.position, _player.transform.position, _groundLayer);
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
            Profiler.BeginSample("Executing Idle State");
            if (_enemyAnimator) _enemyAnimator.PlayAnimation(EnemyAnimator.Animations.Idle);
            _rb.linearVelocity = Vector2.zero;
        }
        else if (_currentState == state.ChaseDirect)
        {
            Profiler.BeginSample("Executing Direct Chase State");
            if (_enemyAnimator) _enemyAnimator.PlayAnimation(EnemyAnimator.Animations.Walk);

            MoveTowards(_player.transform.position, _runSpeed);
        }
        else if (_currentState == state.ChasePathfind)
        {
            Profiler.BeginSample("Executing Path Find State");
            if (_enemyAnimator) _enemyAnimator.PlayAnimation(EnemyAnimator.Animations.Walk);

            Profiler.BeginSample("Gettin path");
            List<Vector3> pathPoints = _AStar.GetPath(transform.position, _player.transform.position);
            Profiler.EndSample();
            if (pathPoints == null)
            {
                _rb.linearVelocity = Vector2.zero;
                Profiler.EndSample();
                return;
            }
            if ((pathPoints[0] - transform.position).magnitude < 1.1f)
            {
                pathPoints.RemoveAt(0);
            }
            MoveTowards(pathPoints[0], _runSpeed);
        }
        else
        {
            Profiler.BeginSample("No State Executed");
        }
        Profiler.EndSample();
    }

    private void MoveTowards(Vector3 targetPosition, float speed)
    {
        Vector2 direction = targetPosition - transform.position;
        direction = CorrectMoveForTerrain(direction.normalized) * speed;
        _rb.linearVelocity = direction;
        transform.eulerAngles = new Vector3(0, 0, Vector2.SignedAngle(Vector2.right, direction) + 90f);
    }
    private Vector3 CorrectMoveForTerrain(Vector3 moveTargetPos) // Blue = Left, Green = Right
    {
        Profiler.BeginSample("Correcting for terrain");
        moveTargetPos = moveTargetPos.normalized;
        Color moveDirectionColor = Color.white; // White by defualt, becomes purple if it has been modified.
        bool hasLeftHit = false;
        bool hasRightHit = false;
        foreach (RayCastSetup rayinfo in _terrainRayChecks)
        {
            //Left
            RaycastHit2D leftHitData = Physics2D.Raycast(transform.position, CustomUtilities.RotateVec2ByDegrees(moveTargetPos, rayinfo.angle), rayinfo.length, _groundLayer);
            if (leftHitData) hasLeftHit = true;
            if (_drawTerrainAvoidenceWhileRunning) Debug.DrawRay(transform.position, CustomUtilities.RotateVec2ByDegrees(moveTargetPos, rayinfo.angle) * rayinfo.length, Color.blue);
            
            //Right
            RaycastHit2D rightHitData = Physics2D.Raycast(transform.position, CustomUtilities.RotateVec2ByDegrees(moveTargetPos, -rayinfo.angle), rayinfo.length, _groundLayer);
            if (rightHitData) hasRightHit = true;
            if (_drawTerrainAvoidenceWhileRunning) Debug.DrawRay(transform.position, CustomUtilities.RotateVec2ByDegrees(moveTargetPos, -rayinfo.angle) * rayinfo.length, Color.green);
        }

        float correction = 20f; // TEMPish
        if (hasLeftHit && !hasRightHit)
        {
            moveTargetPos = CustomUtilities.RotateVec2ByDegrees(moveTargetPos, -correction);
            moveDirectionColor = Color.purple;

        }
        if (hasRightHit && !hasLeftHit)
        {
            moveTargetPos = CustomUtilities.RotateVec2ByDegrees(moveTargetPos, correction);
            moveDirectionColor = Color.purple;

        }

        if (_drawTerrainAvoidenceWhileRunning) 
            Debug.DrawRay(transform.position, moveTargetPos * 2f, moveDirectionColor);
        Profiler.EndSample();
        return moveTargetPos;
    }

    #region Gizmos
    private void OnDrawGizmos()
    {
        if (_drawSightRangeAllways) DrawSightRange();
    }
    private void OnDrawGizmosSelected()
    {
        if (_drawSightRangeWhileSelected) DrawSightRange();
    }

    private void DrawSightRange()
    {
        Gizmos.color = Color.rebeccaPurple;
        Gizmos.DrawWireSphere(transform.position, _sightRange);
    }
    #endregion
}
