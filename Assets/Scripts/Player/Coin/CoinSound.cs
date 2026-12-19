using System;
using UnityEngine;

public class CoinSound : MonoBehaviour
{
    public CoinImpact coinImpact;

    public AudioClip coinHitGroundSound;
    public AudioClip coinFlipSound;

    public AudioClipPlayer audioClipPlayer;

    void Start()
    {
        coinImpact.AnnounceOnImpact += PlayCoinHitGroundSound;
        coinImpact.AnnounceFlipped += PlayCoinFlippedSound;
    }

    private void PlayCoinFlippedSound()
    {
        audioClipPlayer.PlayClip(coinFlipSound);
    }

    private void PlayCoinHitGroundSound()
    {
        audioClipPlayer.PlayClip(coinHitGroundSound);
    }

    private void OnDestroy()
    {
        coinImpact.AnnounceOnImpact -= PlayCoinHitGroundSound;
        coinImpact.AnnounceFlipped -= PlayCoinFlippedSound;
    }
}