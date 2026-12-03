using UnityEngine;

[CreateAssetMenu(fileName = "NewQuest", menuName = "Quests/Quest")]
public class QuestSO : ScriptableObject
{
    public string questName;
    [TextArea] public string questDescription;

    public QuestState questState = QuestState.NotStarted;
}