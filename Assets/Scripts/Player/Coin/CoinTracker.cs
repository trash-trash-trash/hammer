using System;
using System.Collections.Generic;
using UnityEngine;

public class CoinTracker : CoinInventory
{
    [SerializeField] private float coinDetectionRadius = 2f;
    [SerializeField] private LayerMask coinLayer;
    [SerializeField] private GameObject playerPhysicalBody;

    public List<CoinBrain> goldCoins = new List<CoinBrain>();
    public List<CoinBrain> silverCoins = new List<CoinBrain>();

    public bool canPickUpCoins = true;

    public bool testing = true;

    public event Action<int> AnnounceGoldCoinCount;
    public event Action<int> AnnounceSilverCoinCount;

    void Start()
    {
        if (testing)
        {
            SpawnAndAddCoin(10, CoinType.Gold);
            SpawnAndAddCoin(10, CoinType.Silver);
        }
        else
        {
            SpawnAndAddCoin(1, CoinType.Silver);
        }
    }

    public void FlipCanPickUpCoins(bool input)
    {
        canPickUpCoins = input;
    }

    public override void AddCoin(CoinBrain coin)
    {
        if (coinsCollected.Contains(coin))
            return;

        if (coin.coinType == CoinType.Gold)
            goldCoins.Add(coin);
        else
            silverCoins.Add(coin);

        base.AddCoin(coin);
        coin.transform.parent = playerPhysicalBody.transform;
        AnnounceGoldCoinCount?.Invoke(goldCoins.Count);
        AnnounceSilverCoinCount?.Invoke(silverCoins.Count);
    }

    public virtual void UseCoin(CoinBrain usedCoin)
    {
        if (goldCoins.Contains(usedCoin))
            goldCoins.Remove(usedCoin);
        else if (silverCoins.Contains(usedCoin))
            silverCoins.Remove(usedCoin);
        
        base.UseCoin(usedCoin);
        AnnounceGoldCoinCount?.Invoke(goldCoins.Count);
        AnnounceSilverCoinCount?.Invoke(silverCoins.Count);
    }

    private void Update()
    {
        if (!canPickUpCoins)
            return;

        Collider[] hits = Physics.OverlapSphere(
            playerPhysicalBody.transform.position,
            coinDetectionRadius,
            coinLayer
        );

        foreach (Collider hit in hits)
        {
            CoinTimer coinTimer = hit.GetComponentInParent<CoinTimer>();
            CoinBrain coinBrain = hit.GetComponentInParent<CoinBrain>();

            if (coinTimer == null || coinBrain == null)
                continue;

            if (!coinTimer.canCollect || !CanAddCoin(1))
                continue;

            coinBrain.Collect(this);
        }
    }
}