
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public InputAction movementInputAction;
    public InputAction jumpInputAction;
    public InputAction basicAttackInputAction;
    public InputAction upwardAttackInputAction;

    public Vector2 MoveInput => movementInputAction.ReadValue<Vector2>();

    public bool JumpTriggered => jumpInputAction.triggered;
    public bool JumpHeld => jumpInputAction.IsPressed();
    public bool JumpReleased => jumpInputAction.WasReleasedThisFrame();

    public bool BasicAttackTriggered => basicAttackInputAction.triggered;
    public bool BasicAttackHeld => basicAttackInputAction.IsPressed();
    public bool BasicAttackReleased => basicAttackInputAction.WasReleasedThisFrame();

    public bool UpwardAttackTriggered => upwardAttackInputAction.triggered;
    public bool UpwardAttackHeld => upwardAttackInputAction.IsPressed();
    public bool UpwardAttackReleased => upwardAttackInputAction.WasReleasedThisFrame();

    public bool isAttackTriggered => basicAttackInputAction.triggered || upwardAttackInputAction.triggered;

    private void OnEnable()
    {
        movementInputAction.Enable();
        jumpInputAction.Enable();
        basicAttackInputAction.Enable();
    }

    private void OnDisable()
    {
        movementInputAction.Disable();
        jumpInputAction.Disable();
        basicAttackInputAction.Disable();
    }
}