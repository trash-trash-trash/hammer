using System.Collections;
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
        coin.DropGold();
        StartCoroutine(Toss(direction));
    }

    private IEnumerator Toss(Vector3 direction)
    {
        //capture the origin in world space
        Vector3 dropPoint = tossOrigin.position;
        //use the captured, rotation-independent world position
        coinRigidbody.position = dropPoint + Vector3.up * verticalOffset;
        
        coinRigidbody.angularVelocity = Vector3.zero;
        coinRigidbody.linearVelocity = Vector3.zero;

        Vector3 tossVelocity = direction * tossHorizPower;
        tossVelocity.y = tossVertPower;

        yield return new WaitForFixedUpdate();

        coinRigidbody.linearVelocity = tossVelocity;
    }
}