using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthView : MonoBehaviour
{
    public Health health;
    public PlayerSpawn playerSpawn;

    [Header("Sliders")] public Slider healthSlider;
    public Slider damageSlider;

    [Header("Damage Buffer")] public float waitTime = .7f;
    public float decreaseDuration = .1f;

    public Color damageColor = new Color(1f, 0.55f, 0.1f);
    public Color healColor = Color.green;

    private Coroutine damageRoutine;
    private int previousHealth;

    private GameObject playerObj;

    void Awake()
    {
        playerSpawn.AnnouncePlayerSpawned += SetPlayerSliders;
    }

    private void SetPlayerSliders(GameObject obj)
    {
        if (playerObj == null)
        {
            health = obj.GetComponentInParent<Health>();

            healthSlider.maxValue = health.maxHP;
            damageSlider.maxValue = health.maxHP;

            previousHealth = health.currentHP;

            healthSlider.value = previousHealth;
            damageSlider.value = previousHealth;

            health.AnnounceCurrentHealth += SetHealth;
        }
    }

    private void SetHealth(int newHealth)
    {
        healthSlider.value = newHealth;

        // Stop any existing animation
        if (damageRoutine != null)
        {
            StopCoroutine(damageRoutine);
            damageRoutine = null;
        }

        // Damage received
        if (newHealth < previousHealth)
        {
            damageSlider.fillRect.GetComponent<Image>().color = damageColor;

            damageRoutine = StartCoroutine(DelayedDamage());
        }
        // Healing received
        else if (newHealth > previousHealth)
        {
            damageSlider.fillRect.GetComponent<Image>().color = healColor;

            // Clear pending damage when healed
            damageSlider.value = newHealth;
        }

        previousHealth = newHealth;
    }

    private IEnumerator DelayedDamage()
    {
        // Wait before beginning the damage animation
        yield return new WaitForSeconds(waitTime);

        float startValue = damageSlider.value;
        float targetValue = healthSlider.value;

        float timer = 0f;

        while (timer < decreaseDuration)
        {
            timer += Time.deltaTime;

            float percentage = Mathf.Clamp01(timer / decreaseDuration);

            damageSlider.value = Mathf.Lerp(
                startValue,
                targetValue,
                percentage
            );

            yield return null;
        }

        damageSlider.value = targetValue;
        damageRoutine = null;
    }

    private void OnDestroy()
    {
        if (health != null)
            health.AnnounceCurrentHealth -= SetHealth;

        playerSpawn.AnnouncePlayerSpawned -= SetPlayerSliders;
    }
}