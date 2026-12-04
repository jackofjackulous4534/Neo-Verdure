using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitAnchorAndAimAtTarget : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Overides targetTransform")]
    [SerializeField] bool _isTargetMouse = false;
    public Transform targetTransform;

    [Header("Rotating")]
    [SerializeField] bool _rotateTowardsTarget;
    [Tooltip("In Degrees")]
    [SerializeField] float _rotationOffset = 0f;

    
    [Header("Orbiting")]
    public Transform orbitAnchorTransform;
    [SerializeField] bool _orbitTowardsTarget;
    [SerializeField] float _orbitDistance = 0.1f;

    private Vector2 _targetPosition;

    private void FixedUpdate()
    {
        if (!_isTargetMouse && targetTransform == null)
        {
            transform.localPosition = Vector3.zero;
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

        Vector2 selfPos = (Vector2)transform.position;
        float angleToTarget = Vector2.SignedAngle(Vector2.right, ((Vector3)_targetPosition - orbitAnchorTransform.position).normalized);
        angleToTarget += _rotationOffset;

        if (_rotateTowardsTarget)
        {
            transform.eulerAngles = new Vector3(0, 0, angleToTarget);
        }
        if (_orbitTowardsTarget)
        {
            transform.position = orbitAnchorTransform.position + CustomUtilities.GetVectorByAngleAndDistance(_orbitDistance, angleToTarget);
        }
    }
}
