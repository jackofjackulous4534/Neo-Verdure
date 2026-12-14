using UnityEngine;

public class DebugChecking : MonoBehaviour
{
    void Awake()
    {
        Debug.Log(Time.timeScale);
    }
    void Start()
    {
        Debug.Log(Time.timeScale);
    }
}
