using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum HammerState
{
    Idle,
    PullBack,
    Charge,
    Swing,
    Cooldown
}

public class HammerBrain : MonoBehaviour
{
    public HammerAttack attack;
    
    public HammerState hammerState = HammerState.Idle;

    public GameObject idleObj;
    public GameObject pullBackObj;
    public GameObject chargeObj;
    public GameObject swingObj;
    public GameObject cooldownObj;

    private GameObject prevStateObj;

    public Dictionary<HammerState, GameObject> hammerStatesDict = new Dictionary<HammerState, GameObject>();

    public HammerSwing hammerSwing;

    public Transform playerTransform;
    
    public Rigidbody rb;

    public bool nextAttackQueued = false;

    public event Action<HammerState> AnnounceHammerState;

    void Awake()
    {
        hammerStatesDict.Add(HammerState.Idle, idleObj);
        hammerStatesDict.Add(HammerState.PullBack, pullBackObj);
        hammerStatesDict.Add(HammerState.Charge, chargeObj);
        hammerStatesDict.Add(HammerState.Swing, swingObj);
        hammerStatesDict.Add(HammerState.Cooldown, cooldownObj);
        
        ChangeState(HammerState.Idle);
    }

    void Update()
    {
        if (playerTransform == null)
            return;
        
        transform.position = playerTransform.position;
        transform.rotation = playerTransform.rotation * Quaternion.Euler(0f, 90f, 0f);
    }

    public void ChargeAttack()
    {
        if(hammerState == HammerState.Idle)
            ChangeState(HammerState.PullBack);
        
        else if (hammerState == HammerState.Cooldown)
            nextAttackQueued = true;
    }

    public void ReleaseAttack()
    {
        switch (hammerState)
        {
            case HammerState.Idle:
                break;
            
            case HammerState.PullBack:
                ChangeState(HammerState.Idle);
                break;
            
            case  HammerState.Charge:
                ChangeState(HammerState.Swing);
                break;
            case HammerState.Swing:
                break;
            
            case HammerState.Cooldown:
                nextAttackQueued = false;
                break;
        }
    }

    public void ChangeState(HammerState newState)
    {
        if (!hammerStatesDict.TryGetValue(newState, out GameObject stateObj))
            return;

        if (prevStateObj != null)
            prevStateObj.SetActive(false);

        stateObj.SetActive(true);

        prevStateObj = stateObj;
        hammerState = newState;
        
        AnnounceHammerState?.Invoke(newState);
    }
}