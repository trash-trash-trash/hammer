using System;
using System.Collections.Generic;
using UnityEngine;

public class ITalk : MonoBehaviour
{
    public GameObject interactionIndicator;

    private bool playerInRange;

    public DialogueManager dialogueManager;

    public DialogueSO dialogue;

    public event Action<bool> AnnounceStartStopTalking;

    private void Start()
    {
        dialogueManager = DialogueManager.Instance;

        FlipTextBoxOnOff(false);
    }

    public virtual void StartTalking()
    {
        AnnounceStartStopTalking?.Invoke(true);
        dialogueManager.StartConversation(dialogue);
    }

    public void StartTalkingAutomatically()
    {
        PlayerBrain playerBrain = GameController.Instance.playerBrain;

        playerBrain.playerTalk.TalkTo(this);
    }

    public void StopTalking()
    {
        AnnounceStartStopTalking?.Invoke(false);
    }

    public void FlipTextBoxOnOff(bool input)
    {
        if (interactionIndicator != null)
            interactionIndicator.SetActive(input);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            PlayerTalk playerTalk = other.gameObject.GetComponentInParent<PlayerTalk>();
            if (playerTalk != null)
            {
                if (playerTalk.speakingTo == null)
                    playerTalk.speakingTo = this;

                if (!playerTalk.canTalk)
                    playerTalk.FlipCanTalk(true);
            }

            if (!playerTalk.isTalking)
                FlipTextBoxOnOff(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerTalk playerTalk = other.gameObject.GetComponentInParent<PlayerTalk>();
            if (playerTalk != null)
            {
                playerTalk.FlipCanTalk(false);
                playerTalk.speakingTo = null;
            }

            playerInRange = false;
            FlipTextBoxOnOff(false);
        }
    }
}