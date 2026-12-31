using UnityEngine;
using UnityEngine.InputSystem;

public class SCREAM : MonoBehaviour
{
    [SerializeField] InputActionAsset _impu;

    //[RuntimeInitializeOnLoadMethod]
    void Start()
    {
        if (_impu != null)
        {
            _impu.Enable();
        }
    }

    public static void Yell(string statement)
    {
        Debug.Log(statement);
    }
    public void InstanceYell(string statement)
    {
        Yell(statement);
    }
}
