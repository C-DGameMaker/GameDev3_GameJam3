using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

/// <summary>
/// Done by: Charlie Dobson
/// Purpose: Be able to have the player do things. 
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    //Variables
    public static PlayerController movementController;
    [Header("Player Movement Variables")]

    [SerializeField] Rigidbody playerRB;
    [SerializeField] float playerSpeed;
    [SerializeField] float jumpForce;
    [SerializeField] Vector2 movementInput;
    private float turnInput;
    public float turnSpeed = 150f;

    [Header("Player Interaction Variables")]
    public bool canMove;

    [Header("Player Interaction Variables")]
    [SerializeField] Animator playerAnimator;
    private int IsWalkingHash = Animator.StringToHash("IsWalking");
    private int IsJumpingHash = Animator.StringToHash("IsJumping");

    [Header("Player Other")]
    public int gold;

    [SerializeField] IInteractable targetInteractable;
    void Start()
    {
        movementController = this;
       if(playerRB == null)
       {
            playerRB = GetComponent<Rigidbody>();
       }

       if(playerAnimator == null)
       {
            Debug.LogError("The animator should not be null");
       }

        canMove = true;
    }

    // All methods for the player

    public void FixedUpdate()
    {
        HandlePlayerMovement();
        HandlePlayerTurning();
        HandleAnimations();
    }

    #region Movement

    // Takes the variable from the arrow keys, and puts it into a vector two
    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    // Same thing with movement but instead of a vector 2 its a float. 
    public void OnTurn(InputAction.CallbackContext context)
    {
        turnInput = context.ReadValue<float>();
    }

    // If player can't move, then it does nothing. However, if the player can move, turns the player game object the same way you press on the arrow keys. 
    public void HandlePlayerTurning()
    {
        if (canMove == false) return;

        float turn = turnInput * turnSpeed * Time.deltaTime;

        playerRB.MoveRotation(playerRB.rotation * Quaternion.Euler(0, turn, 0));
    }

    // Handle players movement, had to change some stuff to fit with the turning. 
    private void HandlePlayerMovement()
    {
        if (canMove == false) return;
        Vector3 move = (transform.forward * movementInput.y + transform.right * movementInput.x) * playerSpeed * Time.deltaTime; // The transform forward/Transform right are so turning works. 
        playerRB.MovePosition(playerRB.position + move);
    }        

    // When you hit the jump key, you jump. And it sets the isJumpingHash to true. 
    public void Jump()
    {
        if (Mathf.Abs(playerRB.linearVelocity.y) < 0.01f) playerRB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        playerAnimator.SetBool(IsJumpingHash, true);
    }
    #endregion

    #region Interactable
    // All things related to interacting

    // When entering a trigger, see if it has IInteractable. if so, show propmpt
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IInteractable foundInteractable))
        {
            targetInteractable = foundInteractable;
            targetInteractable.ShowPrompt();
        }
    }

    // When exitinf a trigger, see if it has IInteractable. if so, hide propmpt/Make target interactable null. 
    // Redundent to get the compotent, eh
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out IInteractable foundInteractable))
        {
            targetInteractable.HidePrompt();
            targetInteractable = null;
        }
    }

    // Preform interact on an object if they have the Target interactable
    public void OnInteract(InputAction.CallbackContext callback)
    {
        if (callback.performed)
        {
            if (targetInteractable != null)
            {
                targetInteractable.Interact();
            }
        }

    }
    #endregion

    #region Animations

    // Animations didn't end up working in the final build, however there was a time where they did. 
    public void HandleAnimations()
    {
        if (movementInput != Vector2.zero) //Sets the animation for moving
        {
            playerAnimator.SetBool(IsWalkingHash, true);
            playerAnimator.SetBool(IsJumpingHash, false);
        }
        else //Sets the animation for idle
        {
            playerAnimator.SetBool(IsWalkingHash, false);
            playerAnimator.SetBool(IsJumpingHash, false);
        }
    }
    #endregion

    #region Other stuff
    // I put my pause toggle in here cause it made more sense to me for it to be in the player script than the game State script
    public void PauseToggle()
    {
        if (GameManager.Instance.gameStateManager.currentState == GameStates.gamePlay)
        {
            if (GameManager.Instance.gameStateManager.currentState == GameStates.paused) return;
            GameManager.Instance.gameStateManager.SetGameStates(GameStates.paused);
        }
        else if (GameManager.Instance.gameStateManager.currentState == GameStates.paused)
        {
            if (GameManager.Instance.gameStateManager.currentState == GameStates.gamePlay) return;
            GameManager.Instance.gameStateManager.SetGameStates(GameStates.gamePlay);
        }
    }
    #endregion
}
