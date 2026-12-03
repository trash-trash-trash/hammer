using UnityEngine;

public class GroundedComponent : MonoBehaviour, IGetHammered
{
    public LayerMask groundLayers;
    public bool isGrounded;
    
    public bool CanGetHammered()
    {
        return isGrounded;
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