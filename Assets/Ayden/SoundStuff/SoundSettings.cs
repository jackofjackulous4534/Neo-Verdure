using UnityEngine;

[CreateAssetMenu(fileName = "SoundSettings", menuName = "Scriptable Objects/SoundSettings")]
public class SoundSettings : ScriptableObject
{
    public float mainVolume = 0.80f;
    public float musicVolume = 0.80f;
    public float SFXVolume = 0.80f;
}
