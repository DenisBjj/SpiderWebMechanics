using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RBPlayerController : MonoBehaviour
{
    [Header("References")]
    public Transform cameraHolder;

    private Rigidbody rb;

    [Header("Movement")]
    public float moveSpeed = 8f;
    public float airControlMultiplier = 0.4f;
    public float jumpForce = 7f;
    public float gravity = 25f;

    [Header("Ground Check")]
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    [Header("Mouse Look")]
    public float mouseSensitivity = 300f;
    public float mouseSmoothTime = 0.05f;

    private float xRotation;
    private Vector2 currentMouseDelta;
    private Vector2 currentMouseDeltaVelocity;

    private bool isGrounded;

    public bool IsSwinging;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseLook();
        HandleJump();
    }

    void FixedUpdate()
    {
        CheckGround();

        if (!IsSwinging)
        {
            HandleMovement();
        }

        ApplyGravity();
    }

    // -----------------------
    // MOUSE LOOK
    // -----------------------
    void HandleMouseLook()
    {
        Vector2 targetMouseDelta = new Vector2(
            Input.GetAxisRaw("Mouse X"),
            Input.GetAxisRaw("Mouse Y")
        );

        currentMouseDelta = Vector2.SmoothDamp(
            currentMouseDelta,
            targetMouseDelta,
            ref currentMouseDeltaVelocity,
            mouseSmoothTime
        );

        float mouseX = currentMouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = currentMouseDelta.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    // -----------------------
    // MOVEMENT
    // -----------------------
    void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = transform.right * moveX + transform.forward * moveZ;
        moveDirection.Normalize();

        Vector3 velocity = rb.velocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        float controlMultiplier = isGrounded ? 1f : airControlMultiplier;

        Vector3 targetVelocity = moveDirection * moveSpeed;
        Vector3 velocityChange = (targetVelocity - horizontalVelocity) * controlMultiplier;

        rb.AddForce(velocityChange, ForceMode.VelocityChange);
    }

    // -----------------------
    // JUMP
    // -----------------------
    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // -----------------------
    // GRAVITY
    // -----------------------
    void ApplyGravity()
    {
        rb.AddForce(Vector3.down * gravity, ForceMode.Acceleration);
    }

    // -----------------------
    // GROUND CHECK
    // -----------------------
    void CheckGround()
    {

        CapsuleCollider col = GetComponent<CapsuleCollider>();

        float rayDistance = col.height / 2f + 0.2f;

        isGrounded = Physics.Raycast(
           transform.position,
           Vector3.down,
           rayDistance
            );
    }
}