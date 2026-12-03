using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    private const string BgmVolumeKey = "BgmVolume";
    private const string SfxVolumeKey = "SfxVolume";

    [SerializeField] private AudioData _audioData;
    [SerializeField] private AudioMixer _audioMixer;

    public bool BgmMute
    {
        get => _audioData.BgmMute;
        set
        {
            _audioData.BgmMute = value;
            var volume = value ? -80f : _audioData.BgmVolume;
            _audioMixer.SetFloat(BgmVolumeKey, volume);
        }
    }

    public float BgmVolume
    {
        get => _audioData.BgmVolume;
        set
        {
            _audioData.BgmVolume = value;
            if (!_audioData.BgmMute)
            {
                _audioMixer.SetFloat(BgmVolumeKey, value);
            }
        }
    }

    public bool SfxMute
    {
        get => _audioData.SfxMute;
        set
        {
            _audioData.SfxMute = value;
            var volume = value ? -80f : _audioData.SfxVolume;
            _audioMixer.SetFloat(SfxVolumeKey, volume);
        }
    }

    public float SfxVolume
    {
        get => _audioData.SfxVolume;
        set
        {
            _audioData.SfxVolume = value;
            if (!_audioData.SfxMute)
            {
                _audioMixer.SetFloat(SfxVolumeKey, value);
            }
        }
    }

    public void ApplyData(GameSettingsData gameSettingsData)
    {
        _audioData = gameSettingsData.AudioData;
        BgmMute = _audioData.BgmMute;
        SfxMute = _audioData.SfxMute;
    }
}
