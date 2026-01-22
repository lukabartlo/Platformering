using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Vector2 moveDirection;

    private void Start()
    {
        InputHandler.OnMoveInput += SetMoveDirection;
        InputHandler.OnJumpInputDown += JumpAction;
        InputHandler.OnJumpInputUp -= JumpAction;
    }

    public void SetMoveDirection(Vector2 direction)
    {
        moveDirection = direction;
    }
    
    public void Move()
    {
      
    }
    
    public void JumpAction()
    {
        
    }
}
