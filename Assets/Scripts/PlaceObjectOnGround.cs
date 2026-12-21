using UnityEngine;

public class PlaceObjectOnGround : MonoBehaviour
{
    public Rigidbody rb;
    public Collider objectCollider;

    [Header("Settings")]
    public LayerMask groundLayer;
    public float raycastHeight = 1000f;
    public float raycastDistance = 2000f;

    [Header("Debug")]
    public bool showDebug = true;
    public float debugDuration = 5f;

    public void PlaceOnGround()
    {
        Vector3 origin = transform.position + Vector3.up * raycastHeight;

        bool hitGround = Physics.Raycast(
            origin,
            Vector3.down,
            out RaycastHit hit,
            raycastDistance,
            groundLayer
        );

        if (!hitGround)
        {
            Debug.LogWarning("No Ground found!", this);

            if (showDebug)
                Debug.DrawRay(origin, Vector3.down * raycastDistance,
                    Color.red, debugDuration);

            return;
        }

        float bottomOffset = transform.position.y - objectCollider.bounds.min.y;

        Vector3 targetPosition = hit.point + Vector3.up * bottomOffset;

        if (showDebug)
        {
            Debug.DrawLine(origin, hit.point, Color.yellow, debugDuration);
            Debug.DrawRay(hit.point, hit.normal, Color.green, debugDuration);
            Debug.DrawLine(hit.point, targetPosition, Color.cyan, debugDuration);
        }

        rb.position = targetPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}