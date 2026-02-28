using UnityEngine;

public class GrappleDetector : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Grapple Settings")]
    public float maxGrappleDistance = 40f;
    public LayerMask grappleLayer;

    [Header("Debug")]
    public bool drawDebug = true;

    public bool HasValidTarget { get; private set; }
    public Vector3 GrapplePoint { get; private set; }

    void Update()
    {
        DetectGrapplePoint();
    }

    void DetectGrapplePoint()
    {
        RaycastHit hit;

        /*HasValidTarget = Physics.Raycast(
            cameraTransform.position,
            cameraTransform.forward,
            out hit,
            maxGrappleDistance,
            grappleLayer
        );*/
            HasValidTarget = Physics.SphereCast(
            cameraTransform.position,
            1.5f,
            cameraTransform.forward,
            out hit,
            maxGrappleDistance,
            grappleLayer
);

        if (HasValidTarget)
        {
            GrapplePoint = hit.point;

            if (drawDebug)
                Debug.DrawLine(cameraTransform.position, hit.point, Color.green);
        }
        else
        {
            if (drawDebug)
                Debug.DrawRay(cameraTransform.position, cameraTransform.forward * maxGrappleDistance, Color.red);
        }
    }
}