using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public static event Action<Vector2> OnMoveInput;
    public static event Action OnJumpInputDown;
    public static event Action OnJumpInputUp;
    
    
    public void MoveInput(InputAction.CallbackContext ctx)
    {
        OnMoveInput?.Invoke(ctx.ReadValue<Vector2>());
    }
    
    public void JumpInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            OnJumpInputDown?.Invoke();
        }
        if (ctx.canceled)
        {
            OnJumpInputUp?.Invoke();
        }
    }
}
