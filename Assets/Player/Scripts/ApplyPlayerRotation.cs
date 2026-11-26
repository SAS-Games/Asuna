using SAS.StateMachineGraph;
using SAS.Core.BlackboardSystem;
using SAS.Core.TagSystem;
using UnityEngine;


namespace SAS.StateMachineCharacterController
{
    public class ApplyPlayerRotation : IStateAction
    {
        [FieldRequiresSelf] private FSMCharacterController _fsmCharacterController;
        [FieldRequiresSelf] private Transform _transform;

        [FieldRequiresChild()] private Transform _yawTarget;

        private float _turnSmoothTime;
        private float _turnSmoothVelocity;
        private float _minMoveDistance;

        private int _aimKeyHash = Animator.StringToHash("IsAiming");
        private Actor _actor;
        
        void IStateAction.OnInitialize(Actor actor, Tag tag, string key)
        {
            _actor = actor;
            actor.Initialize(this);

            actor.TryGet(new BlackboardKey(key), out _turnSmoothTime);

            _minMoveDistance = actor.GetComponent<CharacterController>().minMoveDistance;
        }

        void IStateAction.Execute(ActionExecuteEvent executeEvent)
        {
            if ( _actor.GetBool(_aimKeyHash))
                HandleAimRotation();
            else
                HandleFreeLookRotation();
        }

        private void HandleFreeLookRotation()
        {
            if (_fsmCharacterController.NormalizedMoveInput <= 0) return;

            Vector3 moveDir = _fsmCharacterController.MovementVector;
            moveDir.y = 0f;

            if (moveDir.sqrMagnitude < _minMoveDistance) return;

            float targetRotation = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg;

            float smoothY = Mathf.SmoothDampAngle(_transform.eulerAngles.y, targetRotation, ref _turnSmoothVelocity,
                _turnSmoothTime);

            _transform.rotation = Quaternion.Euler(0f, smoothY, 0f);
        }

        private void HandleAimRotation()
        {
            if (_yawTarget == null) return;

            Vector3 forward = _yawTarget.forward;
            forward.y = 0f;

            if (forward.sqrMagnitude < 0.001f) return;

            float targetRotation = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;

            float smoothY = Mathf.SmoothDampAngle(_transform.eulerAngles.y, targetRotation, ref _turnSmoothVelocity,
                _turnSmoothTime);

            _transform.rotation = Quaternion.Euler(0f, smoothY, 0f);
        }
    }
}