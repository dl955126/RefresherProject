using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] Animator myAnimator;

    [SerializeField] float moveSpeed;
    [SerializeField] float jumpStrength;

    Vector3 movementVector;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {
        myAnimator.SetFloat("walkSpeed", movementVector.magnitude);
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) 
        { 
            rb.AddForce(Vector3.up * jumpStrength, ForceMode.Impulse);
            myAnimator.SetTrigger("Jump");
        }

    }

    public void OnMovement(InputAction.CallbackContext ctx) 
    {
        Vector2 inputVector = ctx.ReadValue<Vector2>();
        movementVector = new Vector3(inputVector.x, 0 ,inputVector.y);

    }

    private void FixedUpdate()
    {
        rb.AddForce(movementVector * moveSpeed, ForceMode.Acceleration);
    }
}
