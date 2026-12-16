using System;
using UnityEngine;
using UnityEngine.UI;

public class ValueBar : MonoBehaviour, IDisplaysValue
{
    [SerializeField] Image barDisplay;
    [SerializeField] float _currentValue, _maxValue, _minValue;
    public float CurrentValue { get => _currentValue; }
    public event Action<float, float> ValueBarChanged;

    public void Setup(float newCurrent, float newMax, float newMin = 0)
    {
        _currentValue = newCurrent;
        _maxValue = newMax;
        _minValue = newMin;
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
        barDisplay.fillAmount = Mathf.Clamp((_currentValue - _minValue) / (_maxValue - _minValue), 0f, 1f);
        ValueBarChanged?.Invoke(_currentValue, _maxValue);
        Debug.Log("Setting value");
    }

    private void Awake()
    {
        //Debug.Log("WHAT THE FUCK");
        SetValue(_currentValue);
    }
}
