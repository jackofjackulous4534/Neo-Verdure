using System;
using UnityEngine;
using UnityEngine.UI;

public class ValueBar : MonoBehaviour, IDisplaysValue
{
    [SerializeField] Image barDisplay;
    [SerializeField] float _currentValue, _maxValue, _minValue;
    public float CurrentValue { get => _currentValue; }
    public float MaxValue { get => _maxValue; }
    public float MinValue { get => _minValue; }
    public event Action<float> ValueBarChanged;
    public event Action<float, float, float> ValueBarSetUp;

    public void Setup(float newCurrent, float newMax, float newMin = 0)
    {
        _currentValue = newCurrent;
        _maxValue = newMax;
        _minValue = newMin;
        ValueBarSetUp?.Invoke(_currentValue, _maxValue, _minValue);
        SetValue(_currentValue);
    }

    public void SetValue(float newValue)
    {
        _currentValue = Mathf.Clamp(newValue, _minValue, _maxValue);

        if (barDisplay == null)
        {
            Debug.LogError("VALUE BAR INCORRECTLY SET UP");
            return;
        }
        if (_maxValue - _minValue == 0f) barDisplay.fillAmount = 0f; // Avoid dividing by zero.
        else barDisplay.fillAmount = Mathf.Clamp((_currentValue - _minValue) / (_maxValue - _minValue), 0f, 1f);
        ValueBarChanged?.Invoke(_currentValue);
        //Debug.Log("Setting value");
    }

    private void Awake()
    {
        //Debug.Log("WHAT THE FUCK");
        //SetValue(_currentValue);
    }
}
