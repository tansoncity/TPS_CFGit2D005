using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "GameSettings", menuName = "ScriptableObjects/GameSettings", order = 1)]
public class GameSettings : ScriptableObject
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

    private void OnEnable() => Load();

    [ContextMenu("Save")]
    public void Save()
    {
        var json = JsonUtility.ToJson(_gameSettingsData);
        PlayerPrefs.SetString(GameSettingsKey, json);
        PlayerPrefs.Save();
    }

    [ContextMenu("Load")]
    public void Load()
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
