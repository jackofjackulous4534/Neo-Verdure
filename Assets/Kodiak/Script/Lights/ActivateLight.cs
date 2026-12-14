using UnityEngine;

public class ActivateLight : MonoBehaviour
{
    [SerializeField] FlashLightColor lights;
    [SerializeField] OverrideKey key;
    void Awake()
    {
        key = GetComponent<OverrideKey>();
    }
    void Update()
    {
        if (key._pickedUpFirstTime == false)
        {
            ActivateFlash();
        }
    }
    public void ActivateFlash()
    {
        if (lights != null)
        {
            lights.canFlash = true;
        }
    }
}
