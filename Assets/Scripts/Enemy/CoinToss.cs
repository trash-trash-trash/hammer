using UnityEngine;

public class CoinToss : MonoBehaviour
{
    public Transform tossOrigin;

    [Header("Toss Settings")] public float tossVertPower = 5f;
    public float tossHorizPower = 5f;
    public float verticalOffset = 5f;

    public Rigidbody coinRigidbody;

    public void TossRandom(CoinBrain coin)
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        Vector3 direction = new Vector3(
            randomDirection.x,
            0f,
            randomDirection.y
        );

        coinRigidbody = coin.rb;
        coin.Drop();
        Toss(direction);
    }

    private void Toss(Vector3 direction)
    {
        coinRigidbody.position = tossOrigin.position
                                           + Vector3.up * verticalOffset;
        
        coinRigidbody.angularVelocity = Vector3.zero;
        coinRigidbody.linearVelocity = Vector3.zero;

        Vector3 tossVelocity = direction * tossHorizPower;
        tossVelocity.y = tossVertPower;

        coinRigidbody.linearVelocity = tossVelocity;
    }
}