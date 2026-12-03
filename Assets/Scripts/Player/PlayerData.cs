using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance;

    public string playerName = "Hammer Bro";

    private void Awake()
    {
        Instance = this;
    }
}