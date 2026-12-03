using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlMenu : MonoBehaviour
{
    [SerializeField] private GameSettings _gameSettings;
    [SerializeField] private Slider _lookSpeedSlider;
    [SerializeField] private TMP_Text _lookSpeedText;

    private void Start()
    {
        _gameSettings.OnLoad.AddListener(ShowLookSpeedFromGameSettings);
        ShowLookSpeedFromGameSettings(_gameSettings.GameSettingsData);
        _lookSpeedSlider.onValueChanged.AddListener(ApplyLookSpeedToGameSettings);
    }

    private void ShowLookSpeedFromGameSettings(GameSettingsData gameSettingsData) 
    {
        _lookSpeedSlider.value = gameSettingsData.LookSpeed;
        _lookSpeedText.text = gameSettingsData.LookSpeed.ToString();
    }

    public void ApplyLookSpeedToGameSettings(float value) 
    {
        _gameSettings.LookSpeed = Mathf.RoundToInt(value);
        _lookSpeedText.text = _gameSettings.LookSpeed.ToString();
    }
}
