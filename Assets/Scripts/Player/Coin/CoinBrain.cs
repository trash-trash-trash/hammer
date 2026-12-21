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

    public event Action<CoinBrain> AnnounceCollected;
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

        AnnounceCollected?.Invoke(this);
    }

    public void Drop()
    {
        if (coinType == CoinType.Silver)
        {
            coinImpact.FlipLookingToImpact(true);
        }
        else
        {
            coinImpact.FlipLookingToImpact(false);
        }

        transform.SetParent(null, true);

        rb.isKinematic = false;
        rb.useGravity = true;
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