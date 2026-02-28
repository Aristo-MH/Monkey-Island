using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Movement movementScript;

    public AttackSystem attackSystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 movementInput = context.ReadValue<Vector2>();
        movementScript.SetMovementDirection(movementInput);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            movementScript.TriggerJump();
        }
    }

    public void OnThrow(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            attackSystem.ThrowRock();
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            UIManager.Instance.Pause();
        }
    }
}
