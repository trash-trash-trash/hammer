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
        interactionIndicator.SetActive(false);
    }

    public virtual void StartTalking()
    {
        AnnounceStartStopTalking?.Invoke(true);
        dialogueManager.StartConversation(dialogue);
    }

    public void StopTalking()
    {
        AnnounceStartStopTalking?.Invoke(false);
    }

    public void FlipTextBoxOnOff(bool input)
    {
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
                if (!playerTalk.canITalk)
                    playerTalk.FlipCanTalkTo(true);

                if (playerTalk.speakingTo == null)
                    playerTalk.speakingTo = this;
            }

            if (!playerTalk.isTalking)
                FlipTextBoxOnOff(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            FlipTextBoxOnOff(false);

            PlayerTalk playerTalk = other.gameObject.GetComponentInParent<PlayerTalk>();
            if (playerTalk != null)
            {
                playerTalk.FlipCanTalkTo(false);
                playerTalk.speakingTo = null;
            }
        }
    }
}