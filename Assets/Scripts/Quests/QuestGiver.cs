using UnityEngine;

public class QuestGiver : ITalk
{
    public QuestSO quest;

    public DialogueSO notStartedDialogue;
    public DialogueSO inProgressDialogue;
    public DialogueSO completedDialogue;
    public DialogueSO turnedInDialogue;

    public override void StartTalking()
    {
        DialogueSO selectedDialogue = quest.questState switch
        {
            QuestState.NotStarted => notStartedDialogue,
            QuestState.InProgress => inProgressDialogue,
            QuestState.Completed => completedDialogue,
            QuestState.TurnedIn => turnedInDialogue,
            _ => notStartedDialogue
        };
        
        dialogue = selectedDialogue;
        
        base.StartTalking();
    }
}