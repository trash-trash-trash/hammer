using System.Collections.Generic;
using UnityEngine;

public class NailAttachmentPoints : MonoBehaviour
{
    [Header("Nail Attachment Points")]
    public List<Transform> attachmentPoints = new List<Transform>();

    [Header("Random Variation")]
    [SerializeField] private Vector3 positionVariation = new Vector3(0.05f, 0.05f, 0.05f);
    [SerializeField] private Vector3 rotationVariation = new Vector3(20f, 20f, 20f);

    public void AttachNail(GameObject nail)
    {
        if (attachmentPoints.Count == 0)
            return;

        Transform point = attachmentPoints[
            Random.Range(0, attachmentPoints.Count)
        ];

        // Random position offset in the attachment point's local space
        Vector3 randomOffset = new Vector3(
            Random.Range(-positionVariation.x, positionVariation.x),
            Random.Range(-positionVariation.y, positionVariation.y),
            Random.Range(-positionVariation.z, positionVariation.z)
        );

        // Random rotation offset
        Vector3 randomRotation = new Vector3(
            Random.Range(-rotationVariation.x, rotationVariation.x),
            Random.Range(-rotationVariation.y, rotationVariation.y),
            Random.Range(-rotationVariation.z, rotationVariation.z)
        );

        nail.transform.SetParent(point);

        nail.transform.localPosition = randomOffset;
        nail.transform.localRotation = Quaternion.Euler(randomRotation);

        // Disable physics
        Rigidbody rb = nail.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // Disable collisions
        Collider[] colliders = nail.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
            col.enabled = false;
    }
}