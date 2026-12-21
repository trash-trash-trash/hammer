using System;
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public TMP_Text dialogueText;
    public TMP_Text speakerName01Text;
    public TMP_Text speakerName02Text;
    public GameObject dialogueBox;

    public float letterDelay = 0.05f;

    public List<DialogueLine> dialogueLines = new List<DialogueLine>();

    public DialogueSO currentDialogueSO;

    private int currentLine;
    private Coroutine typingCoroutine;
    private bool isTyping;
    private string currentDialogue;

    public event Action AnnounceDialogueDone;

    private void Awake()
    {
        Instance = this;
        dialogueBox.SetActive(false);
    }

    public void StartConversation(DialogueSO newDialogue)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }dialogueText.maxVisibleCharacters = int.MaxValue;

        isTyping = false;

        currentDialogueSO = newDialogue;
        dialogueLines = new List<DialogueLine>(newDialogue.dialogueLines);

        currentLine = 0;
        currentDialogue = "";

        dialogueBox.SetActive(true);
        dialogueText.text = "";

        LoadNextDialogue();
    }

    public void AdvanceDialogue()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);

            dialogueText.maxVisibleCharacters = int.MaxValue;

            isTyping = false;
            typingCoroutine = null;
            return;
        }

        LoadNextDialogue();
    }

    private void LoadNextDialogue()
    {
        if (currentLine >= dialogueLines.Count)
        {
            EndConversation();
            return;
        }

        DialogueLine line = dialogueLines[currentLine];
        currentLine++;

        //quests
        //redo
        if (line.quest != null)
        {
            if (line.acceptQuest)
            {
                QuestTracker.Instance.AcceptQuest(line.quest);
            }

            if (line.completeQuest)
            {
                QuestTracker.Instance.CompleteQuest(line.quest);
            }
        }

        currentDialogue = line.dialogue.Replace(
            "playerName",
            PlayerData.Instance.playerName
        );

        if (line.isPlayer)
        {
            speakerName01Text.text = PlayerData.Instance.playerName;
            speakerName02Text.text = "";
        }
        else
        {
            speakerName01Text.text = "";
            speakerName02Text.text = currentDialogueSO.speaker.speakerName;
        }

        typingCoroutine = StartCoroutine(TypeDialogue());
    }

    private IEnumerator TypeDialogue()
    {
        isTyping = true;

        dialogueText.text = currentDialogue;
        dialogueText.maxVisibleCharacters = 0;

        dialogueText.ForceMeshUpdate();

        int totalCharacters = dialogueText.textInfo.characterCount;

        for (int i = 0; i < totalCharacters; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;

            yield return new WaitForSeconds(letterDelay);
        }

        dialogueText.maxVisibleCharacters = int.MaxValue;

        isTyping = false;
        typingCoroutine = null;
    }

    public void EndConversation()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;

        isTyping = false;
        currentLine = 0;
        currentDialogue = "";

        dialogueLines.Clear();
        dialogueText.text = "";

        }dialogueText.maxVisibleCharacters = int.MaxValue;
        dialogueBox.SetActive(false);

        AnnounceDialogueDone?.Invoke();
    }
}