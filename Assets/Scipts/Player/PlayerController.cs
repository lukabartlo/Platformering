using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Vector2 moveDirection;

    [SerializeField] private Rigidbody2D _rb;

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
      _rb.AddForce(moveDirection, ForceMode2D.Impulse);
    }
    
    public void JumpAction()
    {
        
    }
}
