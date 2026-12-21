using System;
using UnityEngine;

public class PlayerTalk : MonoBehaviour
{
    public DialogueManager dialogueManager;
    public PlayerBrain playerBrain;
    public PlayerInputs playerInputs;

    public bool canTalk = false;
    public bool isTalking = false;

    public ITalk speakingTo;

    private void Start()
    {
        playerInputs.AnnounceE += EPressed;
        playerInputs.AnnounceJ += Jpressed;
        dialogueManager = DialogueManager.Instance;
    }

    public void TalkTo(ITalk iTalk)
    {
        speakingTo = iTalk;
        speakingTo.StartTalking();
        isTalking = true;
        playerBrain.ChangeState(PlayerStates.Talk);

        if (dialogueManager == null)
        {
            dialogueManager = DialogueManager.Instance;
        }

        dialogueManager.AnnounceDialogueDone += StopTalking;
    }

    public void FlipCanTalk(bool input)
    {
        canTalk = input;
    }

    private void Jpressed(bool input)
    {
        EPressed(input);
    }

    private void EPressed(bool input)
    {
        if (!input)
            return;

        if (isTalking)
        {
            dialogueManager.AdvanceDialogue();
            return;
        }

        if (!canTalk)
            return;

        if (speakingTo != null)
            TalkTo(speakingTo);
    }

    public void StopTalking()
    {
        if (speakingTo != null)
        {
            speakingTo.StopTalking();
            isTalking = false;
            playerBrain.ChangeState(PlayerStates.Idle);
            dialogueManager.AnnounceDialogueDone -= StopTalking;
            speakingTo = null;
        }
    }

    private void OnDestroy()
    {
        playerInputs.AnnounceE -= EPressed;
        playerInputs.AnnounceJ -= Jpressed;
    }
}