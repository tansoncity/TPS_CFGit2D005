[System.Serializable]
public class GameSettingsData
{
    public int LookSpeed = 20;
    public AudioData AudioData;
}

[System.Serializable]
public class AudioData
{
    public bool BgmMute;
    public float BgmVolume;
    public bool SfxMute;
    public float SfxVolume;
}