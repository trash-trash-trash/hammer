using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HammerUI : MonoBehaviour
{
    public PlayerSpawn playerSpawn;
    public HammerBrain hammerBrain;

    public Slider hammerSlider;
    public Image backgroundImage;

    [SerializeField] float flashDuration = 0.1f;
    [SerializeField] float holdDuration = 0.3f;

    private Coroutine currentCoro;

    [SerializeField] private Color normalColor = Color.blue;
    [SerializeField] private Color readyColor = Color.red;
    [SerializeField] private Color pullbackColor = Color.lightBlue;
    [SerializeField] private Color swingColor = Color.darkRed;
    [SerializeField] private Color cooldownColor = Color.grey;

    void Start()
    {
        playerSpawn.AnnouncePlayerSpawned += SetHammer;
        hammerSlider.SetValueWithoutNotify(0);

        backgroundImage.color = normalColor;
    }

    private void SetHammer(PlayerBrain playerBrain)
    {
        if(hammerBrain == null)
        {
            hammerBrain = playerBrain.hammerBrain;
            hammerBrain.AnnounceHammerState += SetHammerUI;
        }
    }

    private void SetHammerUI(HammerState hammerState)
    {
        // Stop any previous animation
        if (currentCoro != null)
        {
            StopCoroutine(currentCoro);
            currentCoro = null;
        }

        switch (hammerState)
        {
            case HammerState.Idle:
                hammerSlider.value = 0;
                backgroundImage.color = normalColor;
                break;

            case HammerState.PullBack:
                currentCoro = StartCoroutine(PullBackCoro());
                break;

            case HammerState.Charge:
                hammerSlider.value = 0;
                currentCoro = StartCoroutine(FlashReady());
                break;

            case HammerState.Swing:
                hammerSlider.value = 0;
                backgroundImage.color = swingColor;
                break;

            case HammerState.Cooldown:
                hammerSlider.value = 100;
                currentCoro = StartCoroutine(HammerSwingCooldown());
                break;
        }
    }

    IEnumerator PullBackCoro()
    {
        backgroundImage.color = pullbackColor;
        float elapsed = 0f;

        while (elapsed < hammerBrain.hammerSwing.pullBackDuration)
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / hammerBrain.hammerSwing.pullBackDuration;

            hammerSlider.value = Mathf.Lerp(0, 100, progress);

            yield return null;
        }

        hammerSlider.value = 100;
        currentCoro = null;
    }

    IEnumerator FlashReady()
    {
        while (true)
        {
            // Start / hold gold
            backgroundImage.color = readyColor;
            yield return new WaitForSeconds(holdDuration);

            // Quickly lerp to white
            yield return StartCoroutine(LerpColor(
                readyColor,
                Color.white,
                flashDuration
            ));

            // Hold white
            yield return new WaitForSeconds(holdDuration);

            // Quickly lerp back to gold
            yield return StartCoroutine(LerpColor(
                Color.white,
                readyColor,
                flashDuration
            ));
        }
    }

    IEnumerator LerpColor(Color from, Color to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            backgroundImage.color = Color.Lerp(
                from,
                to,
                elapsed / duration
            );

            yield return null;
        }

        backgroundImage.color = to;
    }

    IEnumerator HammerSwingCooldown()
    {
        backgroundImage.color = cooldownColor;
        float elapsed = 0f;

        while (elapsed < hammerBrain.hammerSwing.swingCooldown)
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / hammerBrain.hammerSwing.swingCooldown;

            // Animate slider from 100 back to 0
            hammerSlider.value = Mathf.Lerp(100, 0, progress);

            yield return null;
        }

        hammerSlider.value = 0;
        currentCoro = null;
    }

    private void OnDestroy()
    {
        if (hammerBrain != null)
            hammerBrain.AnnounceHammerState -= SetHammerUI;
        
        playerSpawn.AnnouncePlayerSpawned -= SetHammer;
    }
}