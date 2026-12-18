using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum PlayerStates
{
    Idle,
    Walk,
    Swing,
    Heal,
    Roll,
    Talk,
    Menu
}

public class PlayerBrain : MonoBehaviour
{
    public PlayerStates currentState;

    public Health playerHealth;
    public PlayerAttack playerAttack;
    public PlayerCoinToss playerCoinToss;
    public PlayerHeal playerHeal;
    public PlayerMovement playerMovement;

    public GameObject idleObj;
    public GameObject walkObj;
    public GameObject swingObj;
    public GameObject healObj;
    public GameObject rollObj;
    public GameObject talkObj;
    public GameObject menuObj;

    private GameObject prevObj;

    public Transform physicalBody;

    public Dictionary<PlayerStates, GameObject> playerStatesDict = new Dictionary<PlayerStates, GameObject>();

    void Start()
    {
        playerStatesDict.Add(PlayerStates.Idle, idleObj);
        playerStatesDict.Add(PlayerStates.Walk, walkObj);
        playerStatesDict.Add(PlayerStates.Swing, swingObj);
        playerStatesDict.Add(PlayerStates.Heal, healObj);
        playerStatesDict.Add(PlayerStates.Roll, rollObj);
        playerStatesDict.Add(PlayerStates.Talk, talkObj);
        playerStatesDict.Add(PlayerStates.Menu, menuObj);

        ChangeState(PlayerStates.Idle);

        playerAttack.hammerBrain.AnnounceHammerState += StopPlayerMovementDuringHammerAttack;
    }

    private void StopPlayerMovementDuringHammerAttack(HammerState hammerState)
    {
        if (hammerState == HammerState.Swing)
        {
           ChangeState(PlayerStates.Swing);
        }
    }

    public void ChangeState(PlayerStates newState)
    {
        if (playerStatesDict.TryGetValue(newState, out GameObject obj))
        {
            if (prevObj != null)
                prevObj.SetActive(false);

            obj.SetActive(true);
            prevObj = obj;
            currentState = newState;
        }
    }

    void OnDestroy()
    {
        playerAttack.hammerBrain.AnnounceHammerState -= StopPlayerMovementDuringHammerAttack;
    }
}