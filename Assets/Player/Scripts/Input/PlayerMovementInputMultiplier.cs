using SAS.Core.TagSystem;
using SAS.StateMachineCharacterController;
using UnityEngine;

public class PlayerMovementInputMultiplier : MonoBehaviour, IMovementInputMultiplier
{
    [FieldRequiresSelf] private InputHandler _inputHandler;

    void Awake()
    {
        this.Initialize();
    }

    private void Start()
    {
    }

    public float Multiplier { get; set; } = 1;

    public void SetWalkMultiplier()
    {
        this.Multiplier = 1;

    }
    public void SetRunMultiplier()
    {
        this.Multiplier = 1;
    }
    
    public void SetAimMovementMultiplier()
    {
        this.Multiplier = 0.6f;
    }
}