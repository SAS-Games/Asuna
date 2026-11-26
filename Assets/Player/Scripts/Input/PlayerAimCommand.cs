using SAS.StateMachineGraph;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimCommand : ChainedInputCommand
{
    protected override string InputActionName { get; } = "Aim";
    private readonly ConditionalInputHandler _phaseStartHandler;
    private readonly ConditionalInputHandler _phaseEndHandler;
    private int _aimKeyHash = Animator.StringToHash("IsAiming");

    public PlayerAimCommand(Actor actor, PlayerMovementInputMultiplier movementInputMultiplier, CameraSwitcher cameraSwitcher)
    {
        _phaseStartHandler = new ConditionalInputHandler(
            () => true,
            _ =>
            {
                actor.SetBool(_aimKeyHash, true);
                movementInputMultiplier.SetAimMovementMultiplier();
                cameraSwitcher.StartAim();
            });

        AddHandler(InputActionPhase.Started, _phaseStartHandler);

        _phaseEndHandler = new ConditionalInputHandler(
            () => true,
            _ =>
            { 
                actor.SetBool(_aimKeyHash, false);
                movementInputMultiplier.SetWalkMultiplier();
                cameraSwitcher.StopAim();
            }
        );
        AddHandler(InputActionPhase.Canceled, _phaseEndHandler);
    }

    public void AddPhaseStartAction(Action<InputAction.CallbackContext> action)
    {
        _phaseStartHandler.AddAction(action);
    }

    public void AddPhaseEndAction(Action<InputAction.CallbackContext> action)
    {
        _phaseEndHandler.AddAction(action);
    }

    public void RemovePhaseStartAction(Action<InputAction.CallbackContext> action)
    {
        _phaseStartHandler.RemoveAction(action);
    }

    public void RemovePhaseEndAction(Action<InputAction.CallbackContext> action)
    {
        _phaseEndHandler.RemoveAction(action);
    }
}