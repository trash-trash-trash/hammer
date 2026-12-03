using System.Collections.Generic;
using UnityEngine;

public class QuestTracker : MonoBehaviour
{
    public static QuestTracker Instance;
    
    public List<QuestSO> allQuests = new List<QuestSO>();

    public List<QuestSO> questsInProgress = new List<QuestSO>();
    public List<QuestSO> completedQuest = new List<QuestSO>();
    
    private void Awake()
    {
        Instance = this;
    }

    public void AcceptQuest(QuestSO quest)
    {
        if (questsInProgress.Contains(quest))
            return;

        quest.questState = QuestState.InProgress;
        
        questsInProgress.Add(quest);
        
        Debug.Log("Added Quest: "+quest.questName+"!");
    }

    public void CompleteQuest(QuestSO quest)
    {
        quest.questState = QuestState.Completed;
        Debug.Log("Completed Quest: "+quest.questName+"!");
    }

    public void TurnInQuest(QuestSO quest)
    {
        questsInProgress.Remove(quest);
        completedQuest.Add(quest);
        quest.questState = QuestState.TurnedIn;
        
        Debug.Log("Turned in Quest: "+quest.questName+"!");
    }

    //reset SO's after play
    public void OnDisable()
    {
        foreach (QuestSO quest in allQuests)
        {
            quest.questState = QuestState.NotStarted;
        }
    }
}