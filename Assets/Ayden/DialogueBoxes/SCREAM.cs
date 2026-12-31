using UnityEngine;

public class SCREAM : MonoBehaviour
{
    public static void Yell()
    {
        Debug.LogAssertion("WHYYYYYYYYYYYYYYY?????");
    }
    public void InstanceYell()
    {
        Yell();
    }
}
