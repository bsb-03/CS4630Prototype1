using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;



public class PlayerController : MonoBehaviour
{
    public Transform resetPoint;

    public float moveSpeed = 5f;

    private Rigidbody rb;
    private Vector2 moveInput;

    private float acceleration = 10.0f;
    private float maxSpeed = 4f;

    private Vector3 floorNormal = Vector3.up;
    public float raycastDistance = 2.0f;
    public LayerMask groundLayer;

    void Start()

    {
        rb = GetComponent<Rigidbody>();

    }



    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("MainMenu");
        }

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal = 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical = -1f;

        if (Keyboard.current.wKey.isPressed)
            vertical = 1f;

        moveInput = new Vector2(horizontal, vertical);
    }

    void HandlePlayerMove()
    {
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);

        // Project first, then normalize
        Vector3 moveDir = Vector3.ProjectOnPlane(input, floorNormal).normalized;

        // Measure speed along the slope, not just horizontally
        Vector3 planeVel = Vector3.ProjectOnPlane(rb.linearVelocity, floorNormal);

        // Accelerate toward the target velocity, so you can still turn at max speed
        Vector3 needed = (moveDir * maxSpeed - planeVel) / Time.fixedDeltaTime;
        rb.AddForce(Vector3.ClampMagnitude(needed, acceleration), ForceMode.Acceleration);
    }

    void FixedUpdate()
    {
        bool grounded = Physics.Raycast(transform.position, Vector3.down,
            out RaycastHit hit, raycastDistance, groundLayer);

        floorNormal = grounded ? hit.normal : Vector3.up;

        // Cancel the part of gravity that pulls you down the slope
        if (grounded)
        {
            Vector3 slopeGravity = Vector3.ProjectOnPlane(Physics.gravity, floorNormal);
            rb.AddForce(-slopeGravity, ForceMode.Acceleration);
        }

        if (moveInput != Vector2.zero)
            HandlePlayerMove();
    }

    public void ResetPlayer()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = resetPoint.position;
        rb.rotation = resetPoint.rotation;
    }
}
