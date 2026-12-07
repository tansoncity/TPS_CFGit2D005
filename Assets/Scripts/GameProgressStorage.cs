using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class GameProgressData
{
    public Vector3 PlayerPosition;
    public Quaternion PlayerRotation;
}

public class GameProgressStorage : MonoBehaviour
{
    [SerializeField] private Transform _player;

    private GameProgressData _gameProgressData = new();

    public UnityEvent<GameProgressData> OnLoad;

    [ContextMenu("Save")]
    public void Save()
    {
        _gameProgressData.PlayerPosition = _player.position;
        _gameProgressData.PlayerRotation = _player.rotation;
        var json = JsonUtility.ToJson(_gameProgressData);
        PlayerPrefs.SetString("GameProgress", json);
        PlayerPrefs.Save();
    }

    [ContextMenu("Load")]
    public void Load()
    {
        if (PlayerPrefs.HasKey("GameProgress"))
        {
            var json = PlayerPrefs.GetString("GameProgress");
            _gameProgressData = JsonUtility.FromJson<GameProgressData>(json);
            _player.position = _gameProgressData.PlayerPosition;
            _player.rotation = _gameProgressData.PlayerRotation;
        }
    }
}
