using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Vector2 moveInput;

    private Rigidbody2D playerRb;
    private Animator AnimController;

    int WalkHashX = Animator.StringToHash("MoveInputX");
    int WalkHashY = Animator.StringToHash("MoveInputY");
    int IsMovingHash = Animator.StringToHash("IsMoving");
    int LastWalkHashX = Animator.StringToHash("LastMoveX");
    int LastWalkHashY = Animator.StringToHash("LastMoveY");
    private void Awake()
    {
        playerRb = GetComponent<Rigidbody2D>();
        if (playerRb == null) Debug.LogError("Rigidbody2D component not found on the player object.");
        AnimController = GetComponentInChildren<Animator>();
    }


    private void Update()
    {
        HandlePlayerAnimations();
    }
    
    private void FixedUpdate()
    {
        HandlePlayerMovement();
    }

    private void LateUpdate()
    {

    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void HandlePlayerMovement()
    {
        playerRb.MovePosition(playerRb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    public void HandlePlayerAnimations()
    {

        if(moveInput != Vector2.zero)
        {
            AnimController.SetFloat(WalkHashX,moveInput.x);
            AnimController.SetFloat(WalkHashY, moveInput.y);
            AnimController.SetFloat(LastWalkHashX, moveInput.x);
            AnimController.SetFloat(LastWalkHashY, moveInput.y);
            AnimController.SetBool(IsMovingHash, true);
        }
        else
        {
            AnimController.SetBool(IsMovingHash, false);
        }





    }



}
















