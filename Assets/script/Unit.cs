using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{

    public string unitName;

    public int DMG;

    public int MaxHP;
    public int CurrentHP;

    public int MaxVC;
    public int CurrentVC;

    public bool TakeDamage(int dmg)
    {
        CurrentHP -= dmg;

        if (CurrentHP <= 0)
            return true;
        else
            return false;
    }

    public void Heal(int amount)
    {
        CurrentVC += amount;
        if (CurrentVC > MaxVC)
        {
            CurrentVC = MaxVC;
        }
    }

    public void VocalCords(int Vocal)
    {
        CurrentVC -= Vocal;
        if (CurrentVC <= 0)
        {
            CurrentVC = 0;
        }
    }
}