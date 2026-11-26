using SAS.Core.TagSystem;
using SAS.StateMachineGraph;
using UnityEngine;

namespace SAS.StateMachineCharacterController
{
    public class AimInputBinding : MonoBehaviour
    {
        [FieldRequiresSelf] private Actor _actor;
        [FieldRequiresSelf] private InputHandler _inputHandler;
        [FieldRequiresSelf] private Animator _animator;
        [FieldRequiresSelf] private PlayerMovementInputMultiplier _movementInputMultiplier;
        [FieldRequiresInScene] private CameraSwitcher _cameraSwitcher;


        void Awake()
        {
            this.Initialize();
        }

        private void Start()
        {
            _inputHandler.RegisterInputCommand("Aim", new PlayerAimCommand(_actor, _movementInputMultiplier, _cameraSwitcher), true);
        }
    }
}