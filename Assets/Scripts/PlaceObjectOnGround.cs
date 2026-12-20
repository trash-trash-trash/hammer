using UnityEngine;

public class PlaceObjectOnGround : MonoBehaviour
{
    public Rigidbody rb;

    public void PlaceOnGround()
    {
        Ray ray = new Ray(transform.position + Vector3.up * 1000f, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, 2000f))
        {
            rb.position = hit.point + Vector3.up * (GetComponent<Collider>().bounds.extents.y);
        }
    }
}