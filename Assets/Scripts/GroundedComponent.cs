using UnityEngine;

public class GroundedComponent : MonoBehaviour, IGetHammered
{
    public LayerMask groundLayers;
    public bool isGrounded;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private float gravityMultiplier = 1.5f;
    [SerializeField] private float gravityRampSpeed = 2f;

    private float currentGravityMultiplier = 1f;

    public bool CanGetHammered()
    {
        return isGrounded;
    }

    private void FixedUpdate()
    {
        if (isGrounded)
        {
            currentGravityMultiplier = 1f;
            return;
        }

        currentGravityMultiplier = Mathf.MoveTowards(
            currentGravityMultiplier,
            gravityMultiplier,
            gravityRampSpeed * Time.fixedDeltaTime
        );

        rb.AddForce(
            Physics.gravity * (currentGravityMultiplier - 1f),
            ForceMode.Acceleration
        );
    }

    private void OnCollisionStay(Collision collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayers) != 0)
            isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayers) != 0)
            isGrounded = false;
    }
}