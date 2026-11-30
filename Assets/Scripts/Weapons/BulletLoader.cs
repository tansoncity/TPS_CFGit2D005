using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class BulletLoader : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Shooting _shooting;
    [SerializeField] private int _capacity = 30;
    [SerializeField] private Rig _leftHandRig;

    public int Capacity => _capacity;

    private int _currentAmmo;
    public int CurrentAmmo
    {
        get => _currentAmmo;
        set {
            _currentAmmo = Mathf.Clamp(value, 0, _capacity);
            if (_currentAmmo == 0)
            {
                _shooting.Lock();
            }
            else
            {
                _shooting.Unlock();
            }
        }
    }

    public void OnBulletShot() => CurrentAmmo--;

    private void Start() => CurrentAmmo = _capacity;

    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            StartCoroutine(Reload());
        }
    }

    private IEnumerator Reload()
    {
        _shooting.Lock();
        _animator.SetTrigger("Reload");
        _leftHandRig.weight = 0;
        yield return new WaitForSeconds(3f);
        CurrentAmmo = _capacity;
        _shooting.Unlock();
        _leftHandRig.weight = 1;
    }
}
