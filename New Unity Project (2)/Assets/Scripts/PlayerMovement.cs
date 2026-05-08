using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.UI;
using TMPro;

//require rigidbody
[RequireComponent(typeof(Rigidbody))]

public class PlayerMovement : MonoBehaviour
{
    #region Variables
    [Header("References")]
    public Transform orientation;
    public Transform playerCam;
    private Rigidbody rb;

    [Header("Movement")]
    public float moveSpeed;
    public float walkSpeed;
    public float groundDrag;
    Coroutine SmoothlyLerpMoveSpeedCo;
    public float maxYSpeed;

    [Header("Jump")]
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool canJump;

    [Header("Dash")]
    public Text txtDashCd;
    public float dashSpeed;
    public float dashSpeedChangeFactor;
    public float dashForce;
    public float dashUpwardsForce;
    public float dashDuration;
    public float dashCooldown;
    public float dashCooldownTimer;
    bool canDash;
    public bool dashing;
    public float maxDashYSpeed;

    [Header("Slope")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;
    bool exitingSlope;

    [Header("Settings")]
    public bool useCameraForward = false;
    public bool allowAllDirections = true;
    public bool disableGravity = false;
    public bool resetVel = true;
    public Slider fovSlider;

    [Header("CameraEffects")]
    public CameraControlls cam;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode dashKey = KeyCode.LeftShift;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask ground;
    bool grounded;

    float xInput;
    float yInput;

    Vector3 moveDirection;

    [Header("Movement State")]
    public MovementState state;
    public enum MovementState
    {
        walking,
        dashing,
        air
    }
    #endregion

    private void Start()
    {
        //assign variables
        walkSpeed = 6;
        moveSpeed = walkSpeed;
        playerHeight = 2;
        groundDrag = 5;

        //jump
        jumpForce = 5f;
        jumpCooldown = 0.25f;
        airMultiplier = 0.4f;
        canJump = true;

        //dash
        dashSpeed = 20;
        canDash = true;
        dashForce = 30f;
        dashUpwardsForce = 0f;
        dashDuration = 0.2f;
        dashCooldown = 5f;
        dashing = false;
        dashSpeedChangeFactor = 50;
        maxDashYSpeed = 15;

        //slope
        maxSlopeAngle = 40f;
        exitingSlope = false;

        //rb
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    private void Update()
    {
        //ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, ground);

        MyInput();

        SpeedControl();

        StateHandler();

        HandleDrag();

        //count down the dash timer
        if(dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
            txtDashCd.text = "";
        }
        else
        {
            txtDashCd.text = "||||||||||||";
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }
    #region Input
    private void MyInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");
        yInput = Input.GetAxisRaw("Vertical");

        //jump
        if(Input.GetKey(jumpKey) && canJump && grounded)
        {
            Jump();
        }

        //dash
        if(Input.GetKey(dashKey) && canDash)
        {
            Dash();
        }
    }
    #endregion

    //make player keep some momentum
    private float desiredMoveSpeed;
    private float lastDesiredMoveSpeed;
    private MovementState lastState;
    private bool keepMomentum;

    private void StateHandler()
    {
        //Mode - dashing
        if (dashing)
        {
            state = MovementState.dashing;
            desiredMoveSpeed = dashSpeed;
            speedChangeFactor = dashSpeedChangeFactor;
        }

        //Mode - walking
        else if (grounded)
        {
            state = MovementState.walking;
            desiredMoveSpeed = walkSpeed;
        }

        //Mode - air
        else
        {
            state = MovementState.air;

            desiredMoveSpeed = walkSpeed;
        }

        //Momentum
        bool desiredMoveSpeedHasChanged = desiredMoveSpeed != lastDesiredMoveSpeed;
        //keep some momentum after dashing
        if (lastState == MovementState.dashing)
            keepMomentum = true;

        if (desiredMoveSpeedHasChanged)
        {
            if (keepMomentum)
            {
                if (SmoothlyLerpMoveSpeedCo != null)
                {
                    StopCoroutine(SmoothlyLerpMoveSpeedCo);
                }
                SmoothlyLerpMoveSpeedCo = StartCoroutine(SmoothlyLerpMoveSpeed());
            }
            else
            {
                if (SmoothlyLerpMoveSpeedCo != null)
                {
                    StopCoroutine(SmoothlyLerpMoveSpeedCo);
                } 
                moveSpeed = desiredMoveSpeed;
            }
        }

        lastDesiredMoveSpeed = desiredMoveSpeed;
        lastState = state;
    }

    private void MovePlayer()
    {
        if (state == MovementState.dashing) return;

        //calculate move direction
        moveDirection = orientation.forward*yInput + orientation.right * xInput;

        // on slope
        if (OnSlope() && !exitingSlope)
        {
            rb.AddForce(GetSlopeMoveDirection() * moveSpeed * 20f, ForceMode.Force);

            if (rb.velocity.y > 0)
                rb.AddForce(Vector3.down * 80f, ForceMode.Force);
        }

        //on ground
        if (grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        //in the air
        else if (!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);

        //turn off gravity while on slope to prevent sliding
        rb.useGravity = !OnSlope();
    }

    private void SpeedControl()
    {
        //limit speed on slope
        if (OnSlope() && !exitingSlope)
        {
            if (rb.velocity.magnitude > moveSpeed)
                rb.velocity = rb.velocity.normalized * moveSpeed;
        }
        else
        {
            Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

            //limit velocity if needed
            if (rb.velocity.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * moveSpeed;
                rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
            }
        }

        //limit y velocity
        if (maxYSpeed != 0 && rb.velocity.y > maxYSpeed)
            rb.velocity = new Vector3(rb.velocity.x, maxYSpeed, rb.velocity.z);
    }

    #region Drag
    //drag
    private void HandleDrag()
    {
        if (state == MovementState.walking)
            rb.drag = groundDrag;
        else
            rb.drag = 0;
    }

    private bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.3f, ground))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }
        else
        {
            return false;
        }
    }
    private Vector3 GetSlopeMoveDirection()
    {
        return Vector3.ProjectOnPlane(moveDirection, slopeHit.normal).normalized;
    }
    #endregion

    #region Jump
    private void Jump()
    {
        exitingSlope = true;
        canJump = false;

        //reset y velocity
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);

        Invoke(nameof(ResetJump), jumpCooldown);
    }

    private void ResetJump()
    {
        canJump = true;
        exitingSlope = false;
    }
    #endregion

    #region Dash
    private void Dash()
    {
        //if still dashing -> can't dash
        if (dashCooldownTimer > 0) return;
        else dashCooldownTimer = dashCooldown;

        dashing = true;
        maxYSpeed = maxDashYSpeed;

        //fov
        float newFov = (float)(fovSlider.value + fovSlider.value * 0.1);
        cam.DoFov((int)Mathf.Round(newFov));

        //check whether to use cam or orientation for dash direction
        Transform forwardT;
        if (useCameraForward)
            forwardT = playerCam;
        else
            forwardT = orientation;

        Vector3 direction = GetDirection(forwardT);

        Vector3 forceToApply = direction * dashForce + orientation.up * dashUpwardsForce;

        //disable gravity while dashing
        if (disableGravity)
            rb.useGravity = false;

        delayedForceToApply = forceToApply;
        Invoke(nameof(DelayedDashForce), 0.025f);

        Invoke(nameof(ResetDash), dashDuration);
    }

    //introduce delay so that the state switches to dashing in time
    private Vector3 delayedForceToApply;
    private void DelayedDashForce()
    {
        FindObjectOfType<AudioManager>().Play("Dash");

        //reset velocity before dashing
        if (resetVel)
            rb.velocity = Vector3.zero;

        //sound effect for dash
        rb.AddForce(delayedForceToApply, ForceMode.Impulse);
    }

    private void ResetDash()
    {
        dashing = false;
        maxYSpeed = 0;

        cam.DoFov(fovSlider.value);

        if (disableGravity)
            rb.useGravity = true;
    }

    //get direction based on the input
    private Vector3 GetDirection(Transform forwardT)
    {
        //get movement inputs
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput= Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3();

        //if allowed all direction -> dash anywhere, if not -> only forward
        if (allowAllDirections)
            direction = forwardT.forward * verticalInput + forwardT.right * horizontalInput;
        else
            direction = forwardT.forward;

        //if no user input -> use forward direction
        if (verticalInput == 0 && horizontalInput == 0)
            direction = forwardT.forward;

        return direction.normalized;
    }
    #endregion

    #region Smoothly transition move speed
    private float speedChangeFactor;
    private IEnumerator SmoothlyLerpMoveSpeed()
    {
        float time = 0;
        float difference = Mathf.Abs(desiredMoveSpeed - moveSpeed);
        float startValue = moveSpeed;

        float boostFactor = speedChangeFactor;

        while (time < difference)
        {
            moveSpeed = Mathf.Lerp(startValue, desiredMoveSpeed, time / difference);

            time += Time.deltaTime * boostFactor;

            yield return null;
        }

        moveSpeed = desiredMoveSpeed;
        speedChangeFactor = 1f;
        keepMomentum = false;
    }
    #endregion
}
