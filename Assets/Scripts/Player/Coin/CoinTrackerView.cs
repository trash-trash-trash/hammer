using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoinTrackerView : MonoBehaviour
{
    public CoinTracker coinTracker;
    public PlayerSpawn playerSpawn;

    //gold coin currency
    public Image coinImage;
    public TMP_Text coinText;

    //silver coin ability
    public Image silverCoinImage;
    public TMP_Text silverCoinText;

    public float pulseScale = 1.3f;
    public float pulseDuration = 0.2f;

    private Vector3 originalScale;

    private GameObject playerObj;

    void Awake()
    {
        originalScale = coinImage.transform.localScale;
        playerSpawn.AnnouncePlayerSpawned += GrabCoinTrackerFromPlayer;
    }

    private void GrabCoinTrackerFromPlayer(PlayerBrain playerBrain)
    {
        if (playerObj == null)
        {
            playerObj = playerBrain.physicalBody.gameObject;

            coinTracker = playerObj.GetComponentInParent<CoinTracker>();
            coinTracker.AnnounceGoldCoinCount += SetCoinText;
            coinTracker.AnnounceSilverCoinCount += SetCoinAbilityText;
        }
    }

    private void SetCoinAbilityText(int amount)
    {
        silverCoinText.text = "x" + amount.ToString("D2");
        Pulse();
    }

    private void SetCoinText(int amount)
    {
        coinText.text = "x" + amount.ToString("D2");
        Pulse();
    }

    public void Pulse()
    {
        coinImage.transform.DOScale(originalScale * pulseScale, pulseDuration)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
                coinImage.transform.DOScale(originalScale, pulseDuration)
                    .SetEase(Ease.InOutSine)
            );
    }

    void OnDestroy()
    {
        if (coinTracker != null)
        {
            coinTracker.AnnounceCoinCount -= SetCoinText;
            coinTracker.AnnounceSilverCoinCount -= SetCoinAbilityText;
        }
    }
}