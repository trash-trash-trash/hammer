using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum PlayerStates
{
    Spawn,
    Idle,
    Walk,
    Swing,
    Heal,
    Roll,
    Talk,
    Menu,
    Dead
}

public class PlayerBrain : MonoBehaviour
{
    public PlayerStates currentState;

    public CoinTracker coinTracker;
    public HammerBrain hammerBrain;
    public Health playerHealth;
    public PlayerAttack playerAttack;
    public PlayerCoinToss playerCoinToss;
    public PlayerInputs playerInputs;
    public PlayerHeal playerHeal;
    public PlayerMovement playerMovement;
    public PlaceObjectOnGround placeObjectOnGround;
    public PlayerStamina playerStamina;
    public PlayerTalk playerTalk;

    public GameObject spawnObj;
    public GameObject idleObj;
    public GameObject walkObj;
    public GameObject swingObj;
    public GameObject healObj;
    public GameObject rollObj;
    public GameObject talkObj;
    public GameObject menuObj;
    public GameObject deadObj;

    private GameObject prevObj;

    public Transform physicalBody;

    public Dictionary<PlayerStates, GameObject> playerStatesDict = new Dictionary<PlayerStates, GameObject>();
    
    public event Action<PlayerStates> AnnouncePlayerState;

    void Start()
    {
        playerStatesDict.Add(PlayerStates.Spawn, spawnObj);
        playerStatesDict.Add(PlayerStates.Idle, idleObj);
        playerStatesDict.Add(PlayerStates.Walk, walkObj);
        playerStatesDict.Add(PlayerStates.Swing, swingObj);
        playerStatesDict.Add(PlayerStates.Heal, healObj);
        playerStatesDict.Add(PlayerStates.Roll, rollObj);
        playerStatesDict.Add(PlayerStates.Talk, talkObj);
        playerStatesDict.Add(PlayerStates.Menu, menuObj);
        playerStatesDict.Add(PlayerStates.Dead, deadObj);

        playerAttack.hammerBrain.AnnounceHammerState += StopPlayerMovementDuringHammerAttack;

        playerHealth.AnnounceIsAlive += Death;
        
        ChangeState(PlayerStates.Spawn);
    }

    public void TurnOffInputs()
    {
        playerAttack.FlipCanAttack(false);
        playerCoinToss.FlipCanToss(false);
        playerMovement.FlipCanMove(false);
        playerMovement.FlipCanRotate(false);
        playerHeal.FlipCanChargeHeal(false);
    }

    public void TurnOnInputs()
    {
        playerAttack.FlipCanAttack(true);
        playerCoinToss.FlipCanToss(true);
        playerMovement.FlipCanMove(true);
        playerMovement.FlipCanRotate(true);
        playerHeal.FlipCanChargeHeal(true);
    }

    private void Death(bool isAlive)
    {
        if (!isAlive)
        {
            ChangeState(PlayerStates.Dead);
        }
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
            Debug.Log(currentState);
        }
        AnnouncePlayerState?.Invoke(currentState);
    }

    void OnDestroy()
    {
        playerAttack.hammerBrain.AnnounceHammerState -= StopPlayerMovementDuringHammerAttack;
    }
}