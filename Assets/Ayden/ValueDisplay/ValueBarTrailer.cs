using UnityEngine;

[RequireComponent(typeof(ValueBar))]
public class ValueBarTrailer : MonoBehaviour
{
    [SerializeField] float _fallbackRate = 0.5f;
    [SerializeField] float _trackingDelay = 1f;
    private float _trackingStartTime;

    [SerializeField] bool _trackAnti = false;
    [SerializeField] ValueBar _trackedBar;
    private ValueBar _vb;

    private float _previousCurrent;

    void Start()
    {
        _vb = GetComponent<ValueBar>();
        _trackedBar.ValueBarChanged += (float _) => { BarChanged(); };
        _trackedBar.ValueBarSetUp += SetupBar;
    }
    private void BarChanged()
    {
        _trackingStartTime = Time.time;
    }
    private void SetupBar(float newCurrent, float newMax, float newMin)
    {
        _vb.Setup(newCurrent, newMax, newMin);
    }

    private void Update()
    {
        if (_vb.CurrentValue == _trackedBar.CurrentValue) return;
        if (_trackAnti)
        {
            Debug.LogWarning("TRACKANTI NOT IMPLIMENTED");
        } else
        {
            if (_vb.CurrentValue < _trackedBar.CurrentValue)
            {
                _vb.SetValue(_trackedBar.CurrentValue);
                return;
            }
            if (!CustomUtilities.HasTimeElapsed(_trackingStartTime, _trackingDelay)) return;
            float newCurrent = Mathf.Clamp(_vb.CurrentValue - _fallbackRate * _trackedBar.MaxValue * Time.deltaTime, _trackedBar.MinValue, _trackedBar.MaxValue);
            _vb.SetValue(newCurrent);
        }
    }
}
