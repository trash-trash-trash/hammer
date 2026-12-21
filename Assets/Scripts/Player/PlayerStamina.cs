
using System;
using System.Collections;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [Header("Stamina")]
    [SerializeField] private float stamina = 100f;
    [SerializeField] private float maxStamina = 100f;

    [Header("Drain")]
    [SerializeField] private float staminaDrainRate = 25f;

    [Header("Recovery")]
    [SerializeField] private float staminaRecoveryRate = 15f;
    [SerializeField] private float exhaustedRecoveryRate = 8f;
    [SerializeField] private float recoveryDelay = 2f;

    public float Stamina => stamina;
    public bool CanSprint => stamina > 0f && !isExhausted;

    private bool isSprinting;
    private bool isExhausted;

    private Coroutine staminaCoroutine;

    public event Action<float> AnnounceStamina;

    private void Start()
    {
        AnnounceStamina?.Invoke(stamina);
    }

    private void Update()
    {
        if (!isSprinting)
            return;

        SetStamina(stamina - staminaDrainRate * Time.deltaTime);

        if (stamina <= 0f)
        {
            SetStamina(0f);

            isSprinting = false;
            isExhausted = true;

            StopRecoveryCoroutine();
            staminaCoroutine = StartCoroutine(RecoverFromExhaustion());
        }
    }

    public void ResetStamina()
    {
        StopRecoveryCoroutine();
        isSprinting = false;
        isExhausted = false;
        stamina = maxStamina;
    }

    private void SetStamina(float value)
    {
        value = Mathf.Clamp(value, 0f, maxStamina);

        if (Mathf.Approximately(stamina, value))
            return;

        stamina = value;
        AnnounceStamina?.Invoke(stamina);
    }

    public void SetSprinting(bool input)
    {
        if (input && !CanSprint)
            input = false;

        // Ignore repeated input
        if (isSprinting == input)
            return;

        isSprinting = input;

        StopRecoveryCoroutine();

        if (!isSprinting)
        {
            if (isExhausted)
                staminaCoroutine = StartCoroutine(RecoverFromExhaustion());
            else
                staminaCoroutine = StartCoroutine(RecoverStamina());
        }
    }

    private IEnumerator RecoverStamina()
    {
        yield return new WaitForSeconds(recoveryDelay);

        while (!isSprinting && stamina < maxStamina)
        {
            SetStamina(stamina + staminaRecoveryRate * Time.deltaTime);
            yield return null;
        }

        staminaCoroutine = null;
    }

    private IEnumerator RecoverFromExhaustion()
    {
        while (stamina < maxStamina)
        {
            SetStamina(stamina + exhaustedRecoveryRate * Time.deltaTime);

            yield return null;
        }

        isExhausted = false;
        staminaCoroutine = null;
    }

    private void StopRecoveryCoroutine()
    {
        if (staminaCoroutine != null)
        {
            StopCoroutine(staminaCoroutine);
            staminaCoroutine = null;
        }
    }

    private void OnDisable()
    {
        StopRecoveryCoroutine();
    }
}
