using System;
using UnityEngine;

public enum CoinType
{
    Gold,
    Silver
}

public class CoinBrain : MonoBehaviour
{
    public CoinType coinType;

    public Rigidbody rb;

    public CoinImpact coinImpact;
    public CoinSpin coinSpin;
    public CoinTimer coinTimer;

    public event Action<CoinType> AnnounceCoinType;

    public event Action AnnounceCollected;
    public event Action AnnounceDropped;

    public void Collect(CoinInventory coinInventory)
    {
        coinTimer.FlipCanCollect(false);
        coinImpact.FlipLookingToImpact(false);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = false;
        rb.isKinematic = true;

        coinInventory.AddCoin(this);

        AnnounceCollected?.Invoke();
    }

    public void DropSilver()
    {
        transform.SetParent(null, true);

        rb.isKinematic = false;
        rb.useGravity = true;

        coinImpact.FlipLookingToImpact(true);
        coinSpin.StartSpin();
        coinTimer.StartTimer();

        AnnounceDropped?.Invoke();
    }

    public void DropGold()
    {
        transform.SetParent(null, true);

        rb.isKinematic = false;
        rb.useGravity = true;

        coinImpact.FlipLookingToImpact(false);
        coinSpin.StartSpin();
        coinTimer.StartTimer();

        AnnounceDropped?.Invoke();
    }

    public void SetCoinType(CoinType newCoinType)
    {
        coinType = newCoinType;
        AnnounceCoinType?.Invoke(coinType);
    }
}