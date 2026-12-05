using System;
using UnityEngine;

public class CoinTracker : MonoBehaviour
{
    public int currentNumberOfCoins;

    public int maxCoins = 99;

    public float coinDetectionRadius = 5f;

    public LayerMask coinLayer;

    public GameObject playerPhysicalBody;

    public event Action<int> AnnounceCoinCount;

    void Start()
    {
        AddCoin(99);
    }

    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(playerPhysicalBody.transform.position, coinDetectionRadius, coinLayer);

        foreach (Collider hit in hits)
        {
            CoinTimer coin = hit.gameObject.GetComponentInParent<CoinTimer>();
            
            Debug.Log(hit.gameObject.name);
            
            if (coin == null || !coin.canCollect || !CanAddCoin(1))
                continue;
            
            CoinBrain coinBrain = hit.gameObject.GetComponentInParent<CoinBrain>();
            coinBrain.Collect();

            AddCoin(1);
            Destroy(hit.gameObject);
        }
    }

    //cant pick up coins if at max
    public bool CanAddCoin(int amount)
    {
        return currentNumberOfCoins + amount <= maxCoins;
    }

    public void AddCoin(int amount)
    {
        currentNumberOfCoins += amount;
        currentNumberOfCoins = Mathf.Clamp(currentNumberOfCoins, 0, maxCoins);
        AnnounceCoinCount?.Invoke(currentNumberOfCoins);
    }

    public void UseCoin()
    {
        currentNumberOfCoins--;
        currentNumberOfCoins = Mathf.Clamp(currentNumberOfCoins, 0, maxCoins);
        AnnounceCoinCount?.Invoke(currentNumberOfCoins);
    }
}