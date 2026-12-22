using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAbilities : MonoBehaviour
{
    public Dictionary<int, PlayerAbility> playerAbilitiesDict = new Dictionary<int, PlayerAbility>();

    public event Action<int> AnnounceAbilityUnlocked;

    void Start()
    {
        PlayerAbility silverCoinAbility = new PlayerAbility(false, 0);
        PlayerAbility healAbility = new PlayerAbility(false, 1);
        PlayerAbility rollAbility = new PlayerAbility(false, 2);

        playerAbilitiesDict.Add(0, silverCoinAbility);
        playerAbilitiesDict.Add(1, healAbility);
        playerAbilitiesDict.Add(2, rollAbility);
    }

    public void UnlockAbility(int abilityIndex)
    {
        if (playerAbilitiesDict.TryGetValue(abilityIndex, out PlayerAbility playerAbility))
        {
            playerAbility.unlocked = true;
            AnnounceAbilityUnlocked?.Invoke(abilityIndex);
        }
    }
}

[Serializable]
public struct PlayerAbility
{
    public bool unlocked;

    public int abilityIndex;

    public PlayerAbility(bool isUnlocked, int index)
    {
        this.unlocked = isUnlocked;
        this.abilityIndex = index;
    }
}