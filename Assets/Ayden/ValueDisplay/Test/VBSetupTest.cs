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
    public void Change(float amount)
    {
        _vb.SetValue(_vb.CurrentValue + amount);
    }
    public void ChangeMax(float amount)
    {
        _vb.Setup(_vb.CurrentValue, _vb.MaxValue + amount, _vb.MinValue);
    }
}
