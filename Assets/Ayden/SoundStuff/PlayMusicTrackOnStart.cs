using UnityEngine;

public class PlayMusicTrackOnStart : MonoBehaviour
{
    [SerializeField] AudioClip _musicTrack;
    [Range(0f,1f)][SerializeField] float _volume = 1.0f;
    [SerializeField] bool _resetTrackIfSame = false;

    void Start()
    {
        if (!_musicTrack)
        {
            Debug.LogError("No music track selected");
            return;
        }
        SoundManager.Instance.PlayMusic(_musicTrack, _volume, _resetTrackIfSame);
    }
}
