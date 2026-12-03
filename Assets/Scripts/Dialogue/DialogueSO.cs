using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/Dialogue")]
public class DialogueSO : ScriptableObject
{
    public SpeakerSO speaker;
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();
}