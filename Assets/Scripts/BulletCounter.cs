using TMPro;
using UnityEngine;

public class BulletCounter : MonoBehaviour
{
    [SerializeField] private BulletLoader _bulletLoader;
    [SerializeField] private TMP_Text _text;

    private int _currentAmmo;

    private void Start() 
    {
        _currentAmmo = _bulletLoader.CurrentAmmo;
         ShowAmmo();  
    }

    private void Update()
    {
        if (_currentAmmo != _bulletLoader.CurrentAmmo)
        {
            _currentAmmo = _bulletLoader.CurrentAmmo;
            ShowAmmo();
        }
    }

    private void ShowAmmo() 
        => _text.text = $"{_currentAmmo}/{_bulletLoader.Capacity}";
}
