using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSliderController : MonoBehaviour
{
    [SerializeField] AudioMixer _audioMixer;
    [SerializeField] SoundSettings _soundSettings;
    [SerializeField] Slider _mainVolumeSlider;
    [SerializeField] Slider _musicVolumeSlider;
    [SerializeField] Slider _SFXVolumeSlider;
    private enum Settings { Main, Music, SFX }

    private void Start()
    {
        if (!_audioMixer || !_soundSettings) return;
        _audioMixer.SetFloat("masterVolume", Mathf.Log10(_soundSettings.mainVolume) * 20f);
        _audioMixer.SetFloat("musicVolume", Mathf.Log10(_soundSettings.musicVolume) * 20f);
        _audioMixer.SetFloat("SFXVolume", Mathf.Log10(_soundSettings.SFXVolume) * 20f);

        if (!_mainVolumeSlider || !_musicVolumeSlider || !_SFXVolumeSlider)
        {
            //Debug.LogError("Missing object(s) in SoundSliderController!");
            return;
        }

        _mainVolumeSlider.value = _soundSettings.mainVolume;
        _musicVolumeSlider.value = _soundSettings.musicVolume;
        _SFXVolumeSlider.value = _soundSettings.SFXVolume;

        _mainVolumeSlider.onValueChanged.AddListener((float v) => { ChangeSetting(Settings.Main, v); });
        _musicVolumeSlider.onValueChanged.AddListener((float v) => { ChangeSetting(Settings.Music, v); });
        _SFXVolumeSlider.onValueChanged.AddListener((float v) => { ChangeSetting(Settings.SFX, v); });
    }
    private void ChangeSetting(Settings setting, float newVolume)
    {
        float adjustedVol = Mathf.Log10(newVolume) * 20f;
        switch(setting)
        {
            case Settings.Main:
                _soundSettings.mainVolume = newVolume;
                _audioMixer.SetFloat("masterVolume", adjustedVol);
                break;
            case Settings.Music:
                _soundSettings.musicVolume = newVolume;
                _audioMixer.SetFloat("musicVolume", adjustedVol);
                break;
            case Settings.SFX:
                _soundSettings.SFXVolume = newVolume;
                _audioMixer.SetFloat("SFXVolume", adjustedVol);
                break;
        }
    }
}
