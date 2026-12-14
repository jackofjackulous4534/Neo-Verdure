using UnityEngine;

[RequireComponent(typeof(ButtonChangeScenes))]
[RequireComponent(typeof(HealthTracker))]
public class MenuOnDeath : MonoBehaviour
{
    private ButtonChangeScenes _sceneChanger;
    private HealthTracker _HT;
    private void Awake()
    {
        _sceneChanger = GetComponent<ButtonChangeScenes>();
        _HT = GetComponent<HealthTracker>();
        _HT.HealthZero += () => { _sceneChanger.SwapToStaticScene(0); };
    }
}
