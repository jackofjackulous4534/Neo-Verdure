using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitAnchorAndAimAtTarget : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] bool _isTargetMouse = false;
    public Transform targetTransform;

    [Header("Rotating")]
    [SerializeField] bool _rotateTowardsTarget;
    [SerializeField] float _rotationOffset = 0f;

    
    [Header("Orbiting")]
    public Transform orbitAnchorTransform;
    [SerializeField] bool _orbitTowardsTarget;
    [SerializeField] float _orbitDistance = 0.1f;

    private Transform _selfTransform;
    private Vector2 _targetPosition;

    private void Awake()
    {
        _selfTransform = GetComponent<Transform>();
    }

    private void FixedUpdate()
    {
        if (!_isTargetMouse && targetTransform == null)
        {
            _selfTransform.localPosition = Vector3.zero;
            return;
        }


        if (_isTargetMouse)
        {
            _targetPosition = CustomUtilities.GetMousePos();
        }
        else
        {
            _targetPosition = (Vector2)targetTransform.position;
        }

        Vector2 selfPos = (Vector2)_selfTransform.position;
        float angleToTarget = CustomUtilities.GetAngleOf2DVect(orbitAnchorTransform.position, _targetPosition);

        angleToTarget += _rotationOffset;

        if (_rotateTowardsTarget)
        {
            transform.eulerAngles = new Vector3(0, 0, angleToTarget);
        }
        if (_orbitTowardsTarget)
        {
            _selfTransform.position = orbitAnchorTransform.position + CustomUtilities.GetVectorByAngleAndDistance(_orbitDistance, angleToTarget);
        }
    }
}
