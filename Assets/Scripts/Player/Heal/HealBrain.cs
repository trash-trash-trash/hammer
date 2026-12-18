using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum HealState
{
    Idle,
    Charging,
    Unleashing,
    Cooldown
}

public class HealBrain : MonoBehaviour
{
    public HealState currentState = HealState.Idle;

    public GameObject idleObj;
    public GameObject chargingObj;
    public GameObject unleashObj;
    public GameObject cooldownObj;

    private GameObject prevObj;

    public Dictionary<HealState, GameObject> healStatesDict = new Dictionary<HealState, GameObject>();

    public PlayerAttack playerAttack;
    public PlayerHeal playerHeal;
    public Health playerHealth;
    public HealExplosion healExplosion;
    public PlayerInputs playerInputs;
    public PlayerMovement playerMovement;

    public bool cancelledCharge = false;

    public float timeSpentCharging = 0f;

    public float minChargeTime = 1f;
    public float maxChargeTime = 5f;

    public int healCharge = 0;

    void Awake()
    {
        healStatesDict.Add(HealState.Idle, idleObj);
        healStatesDict.Add(HealState.Charging, chargingObj);
        healStatesDict.Add(HealState.Unleashing, unleashObj);
        healStatesDict.Add(HealState.Cooldown, cooldownObj);

        ChangeState(HealState.Idle);

        playerInputs.AnnounceI += ChargeHeal;
    }

    private void ChargeHeal(bool input)
    {
        if (input)
        {
            if (playerHeal.canChargeHeal && currentState == HealState.Idle)
            {
                ChangeState(HealState.Charging);
            }

            return;
        }

        // Button released
        if (currentState != HealState.Charging)
            return;

        if (timeSpentCharging < minChargeTime)
            CancelledCharge();
        else
            UnleashedCharge();
    }


    public void ChangeState(HealState newState)
    {
        if (healStatesDict.TryGetValue(newState, out GameObject obj))
        {
            if (prevObj != null)
                prevObj.SetActive(false);

            currentState = newState;
            prevObj = obj;
            obj.SetActive(true);
            Debug.Log(newState);
        }
    }

    public void CancelledCharge()
    {
        cancelledCharge = true;
        ChangeState(HealState.Cooldown);
    }

    public void UnleashedCharge()
    {
        cancelledCharge = false;
        ChangeState(HealState.Unleashing);
    }

    void OnDisable()
    {
        playerInputs.AnnounceI -= ChargeHeal;
    }
}