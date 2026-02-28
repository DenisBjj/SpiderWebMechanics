using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class GrappleSwing : MonoBehaviour
{
    [Header("References")]
    public GrappleDetector detector;

    private Rigidbody rb;

    [Header("Swing Settings")]
    public float swingGravityMultiplier = 1.2f;
    public float airControlForce = 20f;
    public float releaseBoostMultiplier = 1.2f;

    private bool isSwinging;
    private Vector3 grapplePoint;
    private float ropeLength;

    private RBPlayerController controller;



    void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<RBPlayerController>();
    }

    void Update()
    {
        HandleInput();
    }

    void FixedUpdate()
    {

        if (isSwinging)
        {
            Debug.Log("Swing physics running");
            ApplySwingPhysics();
        }
    }

    void HandleInput()
    {
        // Start swing
        if (Input.GetMouseButtonDown(1) && detector.HasValidTarget)
        {
            StartSwing(detector.GrapplePoint);
            Debug.Log(detector.HasValidTarget);
        }

        // Release swing
        if (Input.GetMouseButtonUp(1) && isSwinging)
        {
            StopSwing();
        }
    }

    void StartSwing(Vector3 point)
    {
        /*rb.AddForce(transform.forward * 10f, ForceMode.VelocityChange);
        Debug.Log("SWING STARTED");

        isSwinging = true;
        grapplePoint = point;

        ropeLength = Vector3.Distance(transform.position, grapplePoint);*/
        isSwinging = true;
        controller.IsSwinging = true;

        grapplePoint = point;
        ropeLength = Vector3.Distance(transform.position, grapplePoint);

        // Force into air
        rb.velocity = new Vector3(rb.velocity.x, Mathf.Max(rb.velocity.y, 0f), rb.velocity.z);

        // Small upward pop to leave ground
        rb.AddForce(Vector3.up * 5f, ForceMode.VelocityChange);
    }

    void StopSwing()
    {
        /*isSwinging = false;

        // Optional boost on release
        rb.velocity *= releaseBoostMultiplier;*/
        isSwinging = false;
        controller.IsSwinging = false;

        rb.velocity *= releaseBoostMultiplier;
    }

    void ApplySwingPhysics()
    {
        Vector3 directionToAnchor = (transform.position - grapplePoint);
        float currentDistance = directionToAnchor.magnitude;
        Vector3 ropeDir = directionToAnchor.normalized;

        // 1. Clamp position to rope length
        if (currentDistance > ropeLength)
        {
            /*Vector3 correction = ropeDir * (currentDistance - ropeLength);
            transform.position -= correction;*/
            
                Vector3 correction = ropeDir * (currentDistance - ropeLength);
                rb.position -= correction;
            
        }

        // 2. Remove radial velocity (velocity toward anchor)
        Vector3 velocity = rb.velocity;
        float radialVelocity = Vector3.Dot(velocity, ropeDir);

        if (radialVelocity > 0)
        {
            rb.velocity -= ropeDir * radialVelocity;
        }

        // 3. Apply stronger gravity while swinging
        rb.AddForce(Vector3.down * swingGravityMultiplier, ForceMode.Acceleration);

        // 4. Air control while swinging
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 inputDir = transform.right * moveX + transform.forward * moveZ;
        rb.AddForce(inputDir * airControlForce, ForceMode.Acceleration);

        Debug.DrawLine(transform.position, grapplePoint, Color.yellow);
    }
}
