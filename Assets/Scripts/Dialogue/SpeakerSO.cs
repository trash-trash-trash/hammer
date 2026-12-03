using UnityEngine;

[CreateAssetMenu(fileName = "NewSpeaker", menuName = "Dialogue/Speaker")]
public class SpeakerSO : ScriptableObject
{
    public string speakerName;
    public GameObject speaker;
}