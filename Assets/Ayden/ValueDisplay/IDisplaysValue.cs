using UnityEngine;

public interface IDisplaysValue
{
    void Setup(float newValue, float maxValue, float minValue = 0);
    void SetValue(float newValue);
}
