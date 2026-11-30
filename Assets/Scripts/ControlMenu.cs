using UnityEngine;
using UnityEngine.UI;

public class ControlMenu : MonoBehaviour
{
    [SerializeField] private GameSettings _gameSettings;
    [SerializeField] private Slider _lookSpeedSlider;

    private void Start()
    {
        _gameSettings.OnLoad.AddListener(ShowLookSpeedFromGameSettings);
        ShowLookSpeedFromGameSettings();
        _lookSpeedSlider.onValueChanged.AddListener(ApplyLookSpeedToGameSettings);
    }

    private void ShowLookSpeedFromGameSettings() 
        => _lookSpeedSlider.value = _gameSettings.LookSpeed;

    public void ApplyLookSpeedToGameSettings(float value) 
        => _gameSettings.LookSpeed = Mathf.RoundToInt(value);
}
