using UnityEngine;
using UnityEngine.Events;

public class GameSettings : MonoBehaviour
{
    private const string GameSettingsKey = "GameSettings";

    public UnityEvent<GameSettingsData> OnLoad;

    [SerializeField] private GameSettingsData _gameSettingsData;

    public GameSettingsData GameSettingsData => _gameSettingsData;

    public int LookSpeed {
        get => _gameSettingsData.LookSpeed;
        set {
            _gameSettingsData.LookSpeed = value;
            Save();
        }
    }

    private void Start() => Load();

    [ContextMenu("Save")]
    private void Save()
    {
        var json = JsonUtility.ToJson(_gameSettingsData);
        PlayerPrefs.SetString(GameSettingsKey, json);
        PlayerPrefs.Save();
    }

    [ContextMenu("Load")]
    private void Load()
    {
        if (PlayerPrefs.HasKey(GameSettingsKey))
        {
            var json = PlayerPrefs.GetString(GameSettingsKey);
            try
            {
                var tempData = JsonUtility.FromJson<GameSettingsData>(json);
                if (tempData != null)
                {
                    _gameSettingsData = tempData;
                 }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load game settings: {e.Message}");
            }
            print(json);
        }
        OnLoad?.Invoke(_gameSettingsData);
    }

    [ContextMenu("Clear")]
    private void Clear()
    {
        PlayerPrefs.DeleteKey(GameSettingsKey);
        _gameSettingsData = new GameSettingsData();
        OnLoad?.Invoke(_gameSettingsData);
    }
}
