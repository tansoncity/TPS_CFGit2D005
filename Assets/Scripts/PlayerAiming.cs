using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAiming : MonoBehaviour
{
    [SerializeField] private Transform _cameraTarget;
    [SerializeField] private Transform _weaponHolder;
    [SerializeField] private float _minPitch = -90f;
    [SerializeField] private float _maxPitch = 90f;
    [SerializeField] private CinemachineThirdPersonAim _tpsAim;
    [SerializeField] private Transform _targetMarker;
    [SerializeField] private GameSettings _gameSettings;

    private float LookSpeed => _gameSettings.LookSpeed;

    private InputAction _lookAction;
    private float _pitch;

    private void Start()
    {
        _lookAction = InputSystem.actions["Look"];
        _lookAction.Enable();
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        EventBus.Subscribe<VictoryMessage>(OnVictory);
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        EventBus.Unsubscribe<VictoryMessage>(OnVictory);
    }

    private void Update()
    {
#if UNITY_EDITOR

        if (Time.time < 1f) return;
#endif
        var lookInput = _lookAction.ReadValue<Vector2>();
        UpdateYaw(lookInput.x);
        UpdatePitch(lookInput.y);

        _targetMarker.position = _tpsAim.AimTarget;
        _weaponHolder.LookAt(_targetMarker, Vector3.up);
    }

    private void UpdateYaw(float horizontalInput)
    {
        var deltaAngle = horizontalInput * LookSpeed * Time.deltaTime;
        transform.Rotate(0, deltaAngle, 0);
    }

    private void UpdatePitch(float verticalInput)
    {
        var deltaAngle = -verticalInput * LookSpeed * Time.deltaTime;

        _pitch = Mathf.Clamp(_pitch + deltaAngle, _minPitch, _maxPitch);
        _cameraTarget.localEulerAngles = new Vector3(_pitch, 0, 0);
    }

    private void OnDead() => StopAll();

    private void OnVictory(VictoryMessage message) => StopAll();
    
    private void StopAll() => enabled = false;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (_targetMarker != null)
        {
            Gizmos.DrawSphere(_targetMarker.position, 0.1f);
        }
        if (_cameraTarget != null && _tpsAim != null)
        {
            Gizmos.DrawLine(_cameraTarget.position, _tpsAim.AimTarget);
        }
    }
}
