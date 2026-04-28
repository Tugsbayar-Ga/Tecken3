using System.Data.Common;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    // movement
    float moveSpeed;
    public float walkspeed;
    public float sprintSpeed;

    // drag
    public float grounddrag;

    //jump
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    // Crouch Youtube
    public float crouchspeed;
    public float CrouchYscale;
    private float StartYscale;

    // keybinds
    public KeyCode jumpkey = KeyCode.Space;
    public KeyCode sprintkey = KeyCode.LeftShift;
    public KeyCode crouchkey = KeyCode.LeftControl;

    // player && ground
    public float playerHieght;
    public LayerMask IsGround;
    bool grounded;

    public Transform orientation;

    float horzontalInput;
    float verticalInput;

    Vector3 moveDirection;
    Rigidbody rb;

    public MovementState state;
    public enum MovementState //Youtube
    {
        walking, sprinting, crouching, air
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        readyToJump = true;

        StartYscale = transform.localScale.y;

    }

    // Update is called once per frame
    void Update()
    {
        // ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHieght *0.5f +0.2f, IsGround);

        MyInput();
        SpeedControl();
        StateHandler();

        // drag
        if(grounded)
        rb.linearDamping = grounddrag;
        else
        rb.linearDamping = 0;
    }
    void FixedUpdate()
    {
        MovePLayer();
    }

    void MyInput()
    {
        horzontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // Jump
        if(Input.GetKey(jumpkey) && readyToJump && grounded)
        {
            readyToJump = false;
            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }

        //start crouch
        if (Input.GetKeyDown(crouchkey))
        {
            transform.localScale = new Vector3(transform.localScale.x, CrouchYscale, transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }

        // stop crouch
                if (Input.GetKeyUp(crouchkey))
        {
            transform.localScale = new Vector3(transform.localScale.x, StartYscale, transform.localScale.z);
    }
    }

    void StateHandler()
    {
        // crouching
        if (Input.GetKey(crouchkey))
        {
            state = MovementState.crouching;
            moveSpeed = crouchspeed;
        }

        // sprinting
        if(grounded && Input.GetKey(sprintkey))
        {
            state = MovementState.sprinting;
            moveSpeed = sprintSpeed;
        }
        // walking
        else if (grounded)
        {
            state = MovementState.walking;
            moveSpeed = walkspeed;
        }
        else
        {
            state = MovementState.air;
        }
    }

    void MovePLayer()
    {
        // movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horzontalInput;

        // on ground
        if(grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        // on air
        else if(!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
    }

    void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if(flatVel.magnitude > moveSpeed)
        {
            Vector3 limitVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitVel.x, rb.linearVelocity.y, limitVel.z);
        }
    }

    void Jump()
    {
        // reset Y velocity
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        
    }
    
    void ResetJump()
    {
        readyToJump = true;
    }
}
