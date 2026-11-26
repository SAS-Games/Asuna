using SAS.StateMachineGraph;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRunCommand : ChainedInputCommand
{
    protected override string InputActionName { get; } = "Run";
    private readonly ConditionalInputHandler _phaseStartHandler;
    private readonly ConditionalInputHandler _phaseEndHandler;
    private int _runKeyHash = Animator.StringToHash("Running");
    private int _aimKeyHash = Animator.StringToHash("IsAiming");

    public PlayerRunCommand(Actor actor, PlayerMovementInputMultiplier movementInputMultiplier)
    {
        _phaseStartHandler = new ConditionalInputHandler(
            () => !actor.GetBool(_aimKeyHash),
            _ =>
            {
                movementInputMultiplier.SetRunMultiplier();
            });

        AddHandler(InputActionPhase.Started, _phaseStartHandler);

        _phaseEndHandler = new ConditionalInputHandler(
            () => !actor.GetBool(_aimKeyHash),
            _ =>
            { 
                movementInputMultiplier.SetWalkMultiplier();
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