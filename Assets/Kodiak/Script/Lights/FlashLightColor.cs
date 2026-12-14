using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlashLightColor : MonoBehaviour
{
    [SerializeField] Light2D[] Lights;
    public bool canFlash;
    [SerializeField] float FlashTime;
    [SerializeField] Color offColor;
    [SerializeField] Color onColor;
    void Update()
    {
        if (canFlash)
        {
            FlashTime += Time.deltaTime;
            foreach (var light in Lights)
            {
                if (FlashTime > 0.5f)
                {
                    FlashTime = 0;
                }
                if (FlashTime > 0.25f)
                {
                    light.color = offColor;
                }
                else
                {
                    light.color = onColor;
                }
            }
        }
    }
}
