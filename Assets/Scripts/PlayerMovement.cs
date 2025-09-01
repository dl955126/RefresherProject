using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] Animator myAnimator;
    [SerializeField] Transform myCamera;
    [SerializeField] PlayerHealth myHealth;

    [SerializeField] float moveSpeed;
    [SerializeField] float jumpStrength;
    [SerializeField] float distanceFromGroundToJump;
    bool isGrounded;

    Vector3 movementVector;

    Vector3 cameraFoward;
    Vector3 cameraRight;

    Vector3 fowardMovementVector;
    Vector3 rightMovementVector;
    Vector3 relativeMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        myHealth.currenthealth = myHealth.maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        myAnimator.SetFloat("walkSpeed", movementVector.magnitude);

        //rotate character
        transform.forward = relativeMovement;

        isGrounded = (Physics.Raycast(transform.position, Vector3.down, distanceFromGroundToJump));

        if (isGrounded) 
        {
            myAnimator.SetBool("IsOnGround", true);
        }
        else
        {
            myAnimator.SetBool("IsOnGround", false);
        }


    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && isGrounded) 
        { 
            rb.AddForce(Vector3.up * jumpStrength, ForceMode.Impulse);
            myAnimator.SetTrigger("Jump");

            //test damage
            Damage();
        }

    }

    public void OnMovement(InputAction.CallbackContext ctx) 
    {
        Vector2 inputVector = ctx.ReadValue<Vector2>();
        movementVector = new Vector3(inputVector.x, 0 ,inputVector.y);

        //rotate character
        //transform.forward = movementVector.normalized;

        //allow camera to rotate
        cameraFoward = myCamera.forward;
        cameraRight = myCamera.right;

        cameraFoward.y = 0;
        cameraFoward.Normalize();

        cameraRight.y = 0;
        cameraRight.Normalize();

        fowardMovementVector = movementVector.z * cameraFoward;
        rightMovementVector = movementVector.x * cameraRight;

        relativeMovement = (fowardMovementVector + rightMovementVector) * moveSpeed;



    }

    private void FixedUpdate()
    {
        rb.AddForce(movementVector * moveSpeed, ForceMode.Acceleration);
    }

    public void Damage()
    {
        myHealth.currenthealth -= 1;
    }
}
