using UnityEngine;

public class PlayerSFX : MonoBehaviour
{
    public AudioClip pickupGoldCoin;
    public AudioClip pickupSilverCoin;
    public int lastKnownGoldCount = 0;
    public int lastKnownSilverCount = 0;

    public AudioClip angelicChoir;
    public AudioClip gameOver;

    public AudioClipPlayer audioPlayer;

    public CoinTracker coinTracker;
    public Health playerHealth;
    public HealExplosion healExplosion;

    void Awake()
    {
        coinTracker.AnnounceGoldCoinCount += PlayGoldPickupNoise;
        coinTracker.AnnounceSilverCoinCount += PlaySilverPickupNoise;

        healExplosion.AnnounceHealExplosion += AngelicChoir;

        playerHealth.AnnounceIsAlive += GameOver;
    }

    private void AngelicChoir()
    {
        audioPlayer.PlayClip(angelicChoir);
    }

    private void GameOver(bool isAlive)
    {
        if (!isAlive)
        {
            audioPlayer.PlayClip(gameOver);
        }
    }

    private void PlayGoldPickupNoise(int newCount)
    {
        if (newCount > lastKnownGoldCount)
        {
            lastKnownGoldCount = newCount;
            audioPlayer.PlayClip(pickupGoldCoin);
        }
    }


    private void PlaySilverPickupNoise(int newCount)
    {
        if (newCount > lastKnownSilverCount)
        {
            lastKnownSilverCount = newCount;
            audioPlayer.PlayClip(pickupSilverCoin);
        }
    }

    void OnDestroy()
    {
        coinTracker.AnnounceGoldCoinCount -= PlayGoldPickupNoise;
        coinTracker.AnnounceSilverCoinCount -= PlaySilverPickupNoise;
    }
}