using UnityEngine;

public class PlayerCoinToss : MonoBehaviour
{
    public CoinTracker coinTracker;
    public PlayerInputs playerInputs;
    public Transform coinOriginTransform;
    public GameObject coinPrefab;

    public float tossVertPower = 5f;
    public float tossHorizPower = 5f;

    public float verticalOffset = 5f;

    public Vector2 tossDirection;

    public Vector2 lastHeldDirection;

    public bool canToss = true;

    void OnEnable()
    {
        playerInputs.AnnounceLeftClick += AttemptToTossCoin;
    }

    void Update()
    {
        tossDirection = playerInputs.moveInput;

        if (tossDirection != Vector2.zero)
            lastHeldDirection = playerInputs.moveInput;
    }

    public void FlipCanToss(bool input)
    {
        canToss = input;
    }

    private void AttemptToTossCoin(bool input)
    {
        if (!input || coinTracker.silverCoins.Count <= 0 || !canToss)
            return;

        CoinBrain coin = coinTracker.silverCoins[
            coinTracker.silverCoins.Count - 1
        ];

        coinTracker.UseCoin(coin);

        Rigidbody rb = coin.rb;

        rb.position = coinOriginTransform.position + Vector3.up * verticalOffset;
        rb.rotation = coinOriginTransform.rotation;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Physics.SyncTransforms();
        
        rb.position = coinOriginTransform.position + Vector3.up * verticalOffset;

        Vector2 inputDirection = playerInputs.moveInput;

        if (inputDirection != Vector2.zero)
            lastHeldDirection = inputDirection;
        else
            inputDirection = lastHeldDirection;

        Vector3 direction = new Vector3(inputDirection.x, 0f, inputDirection.y);

        if (direction.sqrMagnitude == 0f)
            direction = coinOriginTransform.forward;

        direction.Normalize();

        Vector3 tossVelocity = direction * tossHorizPower;
        tossVelocity.y = tossVertPower;

        rb.linearVelocity = tossVelocity;
    }

    void OnDisable()
    {
        playerInputs.AnnounceLeftClick -= AttemptToTossCoin;
    }
}