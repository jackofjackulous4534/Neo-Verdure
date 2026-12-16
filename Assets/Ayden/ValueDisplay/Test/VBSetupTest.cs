using Unity.VisualScripting;
using UnityEngine;

public class VBSetupTest : MonoBehaviour
{
    [SerializeField] ValueBar _vb;
    [SerializeField] float _start;
    [SerializeField] float _max;
    void Start()
    {
        _vb.Setup(_start, _max);
    }
}
