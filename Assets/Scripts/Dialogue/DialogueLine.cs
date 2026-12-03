using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    [TextArea(2, 5)]
    public string dialogue;

    public bool isPlayer = false;
    public QuestSO quest;
    public bool acceptQuest;
    public bool completeQuest;
}