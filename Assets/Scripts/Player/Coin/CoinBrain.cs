using System;
using UnityEngine;

public class CoinBrain : MonoBehaviour
{
    public event Action AnnounceCollected;

    public void Collect()
    {
        AnnounceCollected?.Invoke();
    }
}