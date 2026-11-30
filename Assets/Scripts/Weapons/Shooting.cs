using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] private GameObject _canvas;

    protected bool _isLocked;

    public void Hide()
    {
        enabled = false;
        if (_canvas != null)
        {
            _canvas.SetActive(false);
        }
    } 

    public void Show()
    {
        enabled = true;
        if (_canvas != null)
        {
            _canvas.SetActive(true);
        }
    }

    public void Lock() => _isLocked = true;

    public void Unlock() => _isLocked = false;
}
