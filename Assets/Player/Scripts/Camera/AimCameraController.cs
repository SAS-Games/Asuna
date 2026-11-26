using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class AimCameraController : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Transform yawTarget;
    [SerializeField] private Transform pitchTarget;

    [Header("Input")]
    [SerializeField] private InputActionReference lookInput;
    [SerializeField] private InputActionReference switchShoulderInput;

    [Header("Sensitivity")]
    [SerializeField] private float mouseSensitivity = 0.05f;
    [SerializeField] private float gamepadSensitivity = 0.5f;
    [SerializeField] private float sensitivity = 1f;

    [Header("Pitch Limits")]
    [SerializeField] private float pitchMin = -40f;
    [SerializeField] private float pitchMax = 80f;

    [Header("Camera")]
    [SerializeField] private CinemachineThirdPersonFollow aimCam;
    [SerializeField] private float shoulderSwitchSpeed = 5f;

    // Internal state
    private float yaw;
    private float pitch;
    private float targetCameraSide;

    // Cached devices (minor perf improvement)
    private Mouse mouse;
    private Gamepad gamepad;

    private void Awake()
    {
        if (aimCam == null)
            aimCam = GetComponent<CinemachineThirdPersonFollow>();

        targetCameraSide = aimCam.CameraSide;

        mouse = Mouse.current;
        gamepad = Gamepad.current;
    }

    private void OnEnable()
    {
        EnableInputs();
    }

    private void OnDisable()
    {
        DisableInputs();
    }

    private void Start()
    {
        if (yawTarget == null || pitchTarget == null)
        {
            Debug.LogError("AimCameraController: Targets not assigned!", this);
            enabled = false;
            return;
        }

        Vector3 angles = yawTarget.rotation.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    private void Update()
    {
        Vector2 look = ReadLookInput();

        ApplyRotation(look);
        ApplyCameraSide();
    }

    private void EnableInputs()
    {
        if (lookInput != null)
            lookInput.action.Enable();

        if (switchShoulderInput != null)
        {
            switchShoulderInput.action.Enable();
            switchShoulderInput.action.performed += OnSwitchShoulder;
        }
    }

    private void DisableInputs()
    {
        if (lookInput != null)
            lookInput.action.Disable();

        if (switchShoulderInput != null)
        {
            switchShoulderInput.action.performed -= OnSwitchShoulder;
            switchShoulderInput.action.Disable();
        }
    }

    private Vector2 ReadLookInput()
    {
        if (lookInput == null)
            return Vector2.zero;

        Vector2 look = lookInput.action.ReadValue<Vector2>();

        // Refresh devices if needed (hot-plug safety)
        if (mouse == null) mouse = Mouse.current;
        if (gamepad == null) gamepad = Gamepad.current;

        if (mouse != null && mouse.delta.IsActuated())
        {
            look *= mouseSensitivity;
        }
        else if (gamepad != null && gamepad.rightStick.IsActuated())
        {
            look *= gamepadSensitivity;
        }

        return look;
    }
    

    private void ApplyRotation(Vector2 look)
    {
        yaw += look.x * sensitivity;
        pitch -= look.y * sensitivity;

        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);

        yawTarget.rotation = Quaternion.Euler(0f, yaw, 0f);
        pitchTarget.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void ApplyCameraSide()
    {
        if (aimCam == null) 
            return;

        aimCam.CameraSide = Mathf.Lerp(aimCam.CameraSide, targetCameraSide, Time.deltaTime * shoulderSwitchSpeed);
    }
    
    private void OnSwitchShoulder(InputAction.CallbackContext context)
    {
        targetCameraSide = targetCameraSide < 0.5f ? 1f : 0f;
    }
    
    public void SetYawPitchFromCameraForward(Transform cameraTransform)
    {
        if (cameraTransform == null) return;

        Vector3 flatForward = cameraTransform.forward;
        flatForward.y = 0f;

        if (flatForward.sqrMagnitude < 0.001f)
            return;

        yaw = Quaternion.LookRotation(flatForward).eulerAngles.y;

        yawTarget.rotation = Quaternion.Euler(0f, yaw, 0f);

        pitch = 0f;
        pitchTarget.localRotation = Quaternion.Euler(0f, 0f, 0f);
    }
}