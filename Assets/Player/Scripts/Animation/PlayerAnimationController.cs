using SAS.Core.TagSystem;
using SAS.StateMachineCharacterController;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimationController : MonoBehaviour
{
    [FieldRequiresSelf] private Animator _animator;
    [FieldRequiresSelf] private FSMCharacterController _characterController;
    [FieldRequiresSelf] private InputHandler _inputHandler;

    private IInputCommand _sprintCommand;
    private int _runKeyHash = Animator.StringToHash("Running");
    private int _aimKeyHash = Animator.StringToHash("IsAiming");


    private void Awake()
    {
        this.Initialize();
    }

    void Start()
    {
        if (_inputHandler.TryGetInputCommand("Run", out IInputCommand runInputCommand))
        {
            var command = runInputCommand as PlayerRunCommand;
            command.AddPhaseStartAction(OnRunStart);
            command.AddPhaseEndAction(OnRunEnd);
        }

        if (_inputHandler.TryGetInputCommand("Anim", out IInputCommand aimInputCommand))
        {
            var command = aimInputCommand as PlayerAimCommand;
            command.AddPhaseStartAction(OnAimStart);
            command.AddPhaseEndAction(OnAimEnd);
        }
    }

    // Update is called once per frame
    void Update()
    {
        _animator.SetFloat("speed", _characterController.NormalizedMoveInput);
        var moveInput = _inputHandler.MoveInputAction.ReadValue<Vector2>();
        _animator.SetFloat("inputX", moveInput.x);
        _animator.SetFloat("inputY", moveInput.y);
    }

    private void OnRunStart(InputAction.CallbackContext ctx)
    {
        _animator.SetBool(_runKeyHash, true);
    }

    private void OnRunEnd(InputAction.CallbackContext ctx)
    {
        _animator.SetBool(_runKeyHash, false);
    }

    private void OnAimStart(InputAction.CallbackContext ctx)
    {
        _animator.SetBool(_aimKeyHash, true);
    }

    private void OnAimEnd(InputAction.CallbackContext ctx)
    {
        _animator.SetBool(_aimKeyHash, false);
    }
}