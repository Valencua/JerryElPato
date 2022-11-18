using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUnit : MonoBehaviour
{

    public string unitName;
    public int unitLevel;

    public int DMG;

    public int MaxHP;
    public int CurrentHP;

    public int MaxVC;
    public int CurrentVC;

    public int XPValue;
    public int XPMaxValue;

    BaseStats stats;


    private void Start()
    {
        stats = FindObjectOfType<BaseStats>(); 
        SetUnit();
    }

    public void SetUnit()
    {
        unitLevel = stats.LV;
        DMG = stats.DMG;
        MaxHP = stats.HP;
        MaxVC = stats.VC;
        XPMaxValue = stats.XP;
        GainStats();
    }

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

    public void Update()
    {
        if (XPValue >= 30 && unitLevel == 1)
        {
            unitLevel = 2;
            GainStats();
        }
        else if (XPValue >= 50 && unitLevel == 2)
        {
            unitLevel = 3;
            GainStats();
        }
        else if (XPValue >= 100 && unitLevel == 3)
        {
            unitLevel = 4;
            GainStats();
        }
    }

    public void GainStats()
    {
        if (unitLevel == 1)
        {
            XPMaxValue = 30;
        }
        else if (unitLevel == 2)
        {
            MaxHP += 50;
            MaxVC += 30;
            DMG += 13;
            XPMaxValue = 20;
        }
        else if (unitLevel == 3)
        {
            MaxHP += 30;
            MaxVC += 35;
            DMG += 5;
            XPMaxValue = 70;
        }
        else if (unitLevel == 4)
        {
            MaxHP += 80;
            MaxVC += 15;
            DMG += 9;
            XPMaxValue = 100;
        }
        else if (unitLevel == 5)
        {
            MaxHP += 40;
            MaxVC += 25;
            DMG += 13;
            XPMaxValue = 140;
        }
        else if (unitLevel == 6)
        {
            MaxHP += 120;
            MaxVC += 55;
            DMG *= 2;
            XPMaxValue= 200;
        }
        else if (unitLevel == 7)
        {
            MaxHP += 40;
            MaxVC += 20;
            DMG += 20;
            XPMaxValue = 270;
        }
        else if (unitLevel == 8)
        {
            MaxHP += 50;
            MaxVC += 10;
            DMG += 10;
            XPMaxValue = 340;
        }
        else if (unitLevel == 9)
        {
            MaxHP += 120;
            MaxVC += 40;
            DMG += 30;
            XPMaxValue = 470;
        }
        else if (unitLevel == 10)
        {
            MaxHP += 150;
            MaxVC += 100;
            DMG += 60;
        }
    }
}