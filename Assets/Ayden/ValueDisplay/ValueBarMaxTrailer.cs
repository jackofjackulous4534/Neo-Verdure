using UnityEngine;

[RequireComponent(typeof(ValueBar))]
public class ValueBarMaxTrailer : MonoBehaviour
{
    [SerializeField] float _fallbackRate = 0.5f;
    [SerializeField] float _trackingDelay = 1f;
    private float _trackingStartTime = float.NegativeInfinity;

    [SerializeField] ValueBar _trackedBar;
    private ValueBar _vb;

    private float _previousMax = float.NegativeInfinity;
    private bool _firstSetup = true;
    void Start()
    {
        _vb = GetComponent<ValueBar>();
        _vb.Setup(0f, 0f, 0f);
        _trackedBar.ValueBarSetUp += SetupBar;
        SetupBar(_trackedBar.CurrentValue, _trackedBar.MaxValue, _trackedBar.MinValue);
    }
    private void SetupBar(float newCurrent, float newMax, float newMin)
    {
        if (_firstSetup)
        {
            //Debug.Log("First setup down");
            _vb.Setup(0f, newMax, newMin);
            _previousMax = newMax;
            _firstSetup = false;
            return;
        }

        if (newMax < _previousMax)
        {
            _vb.Setup(_vb.CurrentValue - (_previousMax - newMax), newMax, newMin);
        }
        else if (newMax > _previousMax)
        {
            _trackingStartTime = Time.time;
            _vb.Setup(_vb.CurrentValue + (newMax - _previousMax), newMax, newMin);
        }
        _previousMax = newMax;
    }

    private void Update()
    {
        if (_vb.CurrentValue == 0f) return;
        if (!CustomUtilities.HasTimeElapsed(_trackingStartTime, _trackingDelay)) return;
        float newCurrent = Mathf.Clamp(_vb.CurrentValue - _fallbackRate * _trackedBar.MaxValue * Time.deltaTime, 0f, _trackedBar.MaxValue);
        _vb.SetValue(newCurrent);
    }
}
