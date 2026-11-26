using SAS.Core.TagSystem;
using SAS.StateMachineCharacterController;
using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [FieldRequiresSelf] private Animator _animator;
    [FieldRequiresParent] private FSMCharacterController _fsmCharactorController;
    [FieldRequiresParent] private InputHandler _inputHandler;


    private int _hInputHash = Animator.StringToHash("hInput");
    private int _vInputHash = Animator.StringToHash("vInput");
    private int _isWalking = Animator.StringToHash("Walking");

    void Start()
    {
        this.Initialize();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        _animator.SetBool(_isWalking, _fsmCharactorController.Speed > 0);
        var moveInput = _inputHandler.MoveInputAction.ReadValue<Vector2>();
        _animator.SetFloat(_hInputHash, moveInput.y);
        _animator.SetFloat(_vInputHash, moveInput.x);
    }
}
