using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int currentHP;
    public int maxHP;

    public bool isAlive = false;

    public bool canTakeDamage = true;

    public bool damageReduced = false;

    public event Action<int> AnnounceCurrentHealth;

    public event Action<bool> AnnounceIsAlive;

    void Awake()
    {
        Res();
    }

    public void Res()
    {
        ChangeHP(maxHP);
    }

    public void Kill()
    {
        ChangeHP(-maxHP);
    }

    public void FlipCanTakeDamage(bool input)
    {
        canTakeDamage = input;
    }

    public void FlipReduceDamage(bool input)
    {
        damageReduced = input;
    }

    public void ChangeHP(int amount)
    {
        //immune to damage, ie negative amount
        if (amount < 0)
        {
            if (!canTakeDamage)
            {
                return;
            }

            //reduces all damage to -1
            if (damageReduced)
            {
                amount = -1;
            }
        }
        
        currentHP += amount;
        if (currentHP >= maxHP)
            currentHP = maxHP;
        
        if (currentHP <= 0)
        {
            currentHP = 0;
            isAlive = false;
        }
        else
        {
            isAlive = true;
        }
        
        
        Debug.Log("Changed HP by "+amount);
        AnnounceCurrentHealth?.Invoke(currentHP);
        AnnounceIsAlive?.Invoke(isAlive);
    }
}