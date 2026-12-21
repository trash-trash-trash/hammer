using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SoundMemory
{
    public CoinBrain coinBrain;
    public Vector3 soundPosition;
    public float timeHeard;

    public Action<CoinBrain> collectedCallback;

    public SoundMemory(CoinBrain coin, Vector3 position)
    {
        coinBrain = coin;
        soundPosition = position;
        timeHeard = Time.time;
    }
}

public class CoinMemory : MonoBehaviour, IHear
{
    public List<SoundMemory> soundMemories = new List<SoundMemory>();

    public float memoryDuration = 10f;

    private Dictionary<SoundMemory, Coroutine> memoryCoroutines =
        new Dictionary<SoundMemory, Coroutine>();

    public CoinBrain mostRecentCoin;

    public event Action<bool> AnnounceMemoryNoMemory;

    public void HeardNoise(GameObject sourceObject, Vector3 soundPosition)
    {
        if (sourceObject == null)
            return;

        CoinBrain coin = sourceObject.GetComponent<CoinBrain>();

        if (coin == null)
            return;

        foreach (SoundMemory memory in soundMemories)
        {
            if (memory.coinBrain == coin)
            {
                memory.soundPosition = soundPosition;
                memory.timeHeard = Time.time;

                StopCoroutine(memoryCoroutines[memory]);
                memoryCoroutines[memory] = StartCoroutine(CountdownToRemoveMemory(memory));
                UpdateMostRecentCoin();
                return;
            }
        }

        SoundMemory newMemory = new SoundMemory(coin, soundPosition);

        soundMemories.Add(newMemory);

        newMemory.collectedCallback = (coinBrain) => RemoveMemory(newMemory);
        coin.AnnounceCollected += newMemory.collectedCallback;

        UpdateMostRecentCoin();

        StartCountdown(newMemory);

        AnnounceMemoryNoMemory?.Invoke(true);
    }

    public SoundMemory SortMemoriesByDistance()
    {
        if (soundMemories.Count == 0)
            return null;

        soundMemories.Sort((a, b) =>
            (a.coinBrain.transform.position - transform.position).sqrMagnitude
            .CompareTo(
                (b.coinBrain.transform.position - transform.position).sqrMagnitude
            )
        );

        return soundMemories[0];
    }

    private void StartCountdown(SoundMemory memory)
    {
        Coroutine countdown = StartCoroutine(CountdownToRemoveMemory(memory));
        memoryCoroutines.Add(memory, countdown);
    }

    private IEnumerator CountdownToRemoveMemory(SoundMemory memory)
    {
        yield return new WaitForSeconds(memoryDuration);

        RemoveMemory(memory);
    }

    private void UpdateMostRecentCoin()
    {
        mostRecentCoin = null;

        if (soundMemories.Count == 0)
            return;

        SoundMemory mostRecentMemory = soundMemories[0];

        foreach (SoundMemory memory in soundMemories)
        {
            if (memory.timeHeard > mostRecentMemory.timeHeard)
                mostRecentMemory = memory;
        }

        mostRecentCoin = mostRecentMemory.coinBrain;
    }

    private void RemoveMemory(SoundMemory memory)
    {
        if (memory.coinBrain != null)
            memory.coinBrain.AnnounceCollected -= memory.collectedCallback;

        if (memoryCoroutines.TryGetValue(memory, out Coroutine countdown))
        {
            StopCoroutine(countdown);
            memoryCoroutines.Remove(memory);
        }

        soundMemories.Remove(memory);

        UpdateMostRecentCoin();

        if (soundMemories.Count == 0)
            AnnounceMemoryNoMemory?.Invoke(false);
    }
}