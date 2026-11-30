using UnityEngine;
using UnityEngine.Events;

public class GameSettings : MonoBehaviour
{
    private const string LookSpeedKey = "LookSpeed";
    public UnityEvent OnLoad;

    [SerializeField] private int _lookSpeed = 60;
    public int LookSpeed {
        get => _lookSpeed;
        set {
            _lookSpeed = value;
            Save();
        }
    }

    private void Start() => Load();

    private void Save()
    {
        PlayerPrefs.SetInt(LookSpeedKey, _lookSpeed);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (PlayerPrefs.HasKey(LookSpeedKey))
        {
            _lookSpeed = PlayerPrefs.GetInt(LookSpeedKey, 60);
        }
        OnLoad?.Invoke();
    }
}
