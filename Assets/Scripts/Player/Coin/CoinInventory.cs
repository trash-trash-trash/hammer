using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinInventory : MonoBehaviour
{
    [SerializeField] protected int maxCoins = 99;

    public List<CoinBrain> coinsCollected = new List<CoinBrain>();

    public int CurrentNumberOfCoins => coinsCollected.Count;

    public event Action<int> AnnounceCoinCount;

    public GameObject coinPrefab;

    public bool CanAddCoin(int amount)
    {
        return coinsCollected.Count + amount <= maxCoins;
    }

    public virtual void SpawnAndAddCoin(int amount, CoinType coinType)
    {
        StartCoroutine(SpawnAndAddCoinsCoro(amount, coinType));
    }

    private IEnumerator SpawnAndAddCoinsCoro(int amount, CoinType coinType)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject coin = Instantiate(coinPrefab);
            CoinBrain coinBrain = coin.GetComponent<CoinBrain>();

            coinBrain.SetCoinType(coinType);
            coinBrain.Collect(this);

            yield return new WaitForFixedUpdate();
        }
    }

    public virtual void AddCoin(CoinBrain coin)
    {
        coinsCollected.Add(coin);
        coin.transform.SetParent(transform);
        AnnounceCoinCount?.Invoke(CurrentNumberOfCoins);
    }

    //also removes
    public virtual void UseCoin(CoinBrain usedCoin)
    {
        if (coinsCollected.Count <= 0)
            return;

        if (coinsCollected.Contains(usedCoin))
        {
            coinsCollected.Remove(usedCoin);

            //cant be right
            if (usedCoin.coinType == CoinType.Gold)
                usedCoin.DropGold();
            else
                usedCoin.DropSilver();

            AnnounceCoinCount?.Invoke(CurrentNumberOfCoins);
        }
    }
}