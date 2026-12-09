using UnityEngine;
using UnityEngine.UI;

public class ValueBar : MonoBehaviour, IDisplaysValue
{
    [SerializeField] Image barDisplay;
    [SerializeField] float currentValue, maxValue, minValue;
    public void Setup(float newCurrent, float newMax, float newMin = 0)
    {
        Debug.Log("SETTING NEW MAX ARMOR IN BAR");
        Debug.Log(newMax);
        currentValue = newCurrent;
        maxValue = newMax;
        minValue = newMin;
        Debug.Log("DIS IS DA MAX");
        Debug.Log(maxValue);
        SetValue(currentValue);
    }

    public void SetValue(float newValue)
    {
        currentValue = Mathf.Clamp(newValue, minValue, maxValue);

        if (barDisplay == null)
        {
            Debug.LogError("VALUE BAR INCORRECTLY SET UP");
            return;
        }
        barDisplay.fillAmount = Mathf.Clamp((currentValue - minValue) / (maxValue - minValue), 0f, 1f);
    }

    private void Awake()
    {
        //SetValue(currentValue);
    }
}
