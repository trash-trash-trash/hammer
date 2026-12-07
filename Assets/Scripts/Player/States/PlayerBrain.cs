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
    Talk,
    Menu
}

public class PlayerBrain : MonoBehaviour
{
    public PlayerStates currentState;

    public PlayerAttack playerAttack;
    public PlayerCoinToss playerCoinToss;
    public PlayerMovement playerMovement;

    public GameObject idleObj;
    public GameObject walkObj;
    public GameObject swingObj;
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
        playerStatesDict.Add(PlayerStates.Talk, talkObj);
        playerStatesDict.Add(PlayerStates.Menu, menuObj);

        ChangeState(PlayerStates.Idle);

        playerAttack.hammerBrain.AnnounceHammerState += StopPlayerMovementDuringHammerAttack;
    }

    private void StopPlayerMovementDuringHammerAttack(HammerState hammerState)
    {
        if (hammerState == HammerState.Swing)
        {
            playerMovement.FlipCanMove(false);
            StartCoroutine(CooldownTilPlayerCanMoveAgain());
        }
    }

    IEnumerator CooldownTilPlayerCanMoveAgain()
    {
        yield return new WaitForSeconds(playerAttack.hammerBrain.hammerSwing.slamDuration);
        yield return new WaitForSeconds(playerAttack.hammerBrain.hammerSwing.swingCooldown/2);
        
        playerMovement.FlipCanMove(true);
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