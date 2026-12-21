using System.Collections.Generic;
using UnityEngine;

public class LevelCoinSpawner : MonoBehaviour
{
    public PlayerSpawn playerSpawn;
    public CoinTracker playerCoinTracker;

    public List<CoinBrain> coinsInLevel = new List<CoinBrain>();

    private Dictionary<CoinBrain, Vector3> coinStartingPositions =
        new Dictionary<CoinBrain, Vector3>();
    public List<Vector3> coinStartingLocations = new List<Vector3>();

    public List<CoinBrain> coinsCollectedByPlayer =
        new List<CoinBrain>();

    public HashSet<CoinBrain> coinsSavedAtCheckpoint =
        new HashSet<CoinBrain>();

    public Checkpoint checkpoint;

    private void Awake()
    {
        playerSpawn.AnnouncePlayerSpawned += PlayerSpawnedForFirstTime;
    }

    private void PlayerSpawnedForFirstTime(PlayerBrain playerBrain)
    {
        playerCoinTracker = playerBrain.coinTracker;
        playerSpawn.AnnouncePlayerSpawned -= PlayerSpawnedForFirstTime;

        foreach (CoinBrain coin in coinsInLevel)
        {
            coinStartingPositions.Add(coin, coin.transform.position);
            coinStartingLocations.Add(coin.transform.position);
            coin.AnnounceCollected += AddCollectedCoin;
        }

        checkpoint.AnnouncePlayerHitCheckpoint += SavePickedUpCoins;

        playerSpawn.AnnouncePlayerSpawned += PlayerDiedAndRespawned;
    }

    private void AddCollectedCoin(CoinBrain coin)
    {
        if (!coinsCollectedByPlayer.Contains(coin))
            coinsCollectedByPlayer.Add(coin);
    }

    private void SavePickedUpCoins(Checkpoint obj)
    {
        foreach (CoinBrain coin in coinsCollectedByPlayer)
        {
            coinsSavedAtCheckpoint.Add(coin);
        }

        coinsCollectedByPlayer.Clear();

        Debug.Log("Coins saved at checkpoint!");
    }

    private void PlayerDiedAndRespawned(PlayerBrain obj)
    {
        RestoreCoins();
    }

    private void RestoreCoins()
    {
        foreach (CoinBrain coin in coinsCollectedByPlayer)
        {
            if (coinsSavedAtCheckpoint.Contains(coin))
                continue;

            coin.transform.SetParent(null, true);

            coin.rb.isKinematic = true;
            coin.rb.position = coinStartingPositions[coin];

            playerCoinTracker.UseCoin(coin);
        }

        coinsCollectedByPlayer.Clear();
    }

    private void OnDestroy()
    {
        if (playerSpawn != null)
        {
            playerSpawn.AnnouncePlayerSpawned -= PlayerSpawnedForFirstTime;
            playerSpawn.AnnouncePlayerSpawned -= PlayerDiedAndRespawned;
        }

        if (checkpoint != null)
            checkpoint.AnnouncePlayerHitCheckpoint -= SavePickedUpCoins;

        foreach (CoinBrain coin in coinsInLevel)
        {
            if (coin != null)
                coin.AnnounceCollected -= AddCollectedCoin;
        }
    }
}