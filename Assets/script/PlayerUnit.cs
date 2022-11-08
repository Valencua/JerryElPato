using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUnit : MonoBehaviour
{

    public string unitName;
    public int unitLevel;
    public int CurrentLV;

    public int damage;
    public int ExtraDMG;

    public int MaxHP;
    public int CurrentHP;
    public int ExtraHP;

    public int MaxVocalCords;
    public int CurrentVocalCords;
    public int ExtraVC;

    public int XPValue;
    public int XPMaxValue;
    public int ExtraXP;

    BaseStats Stats;


    private void Start()
    {
        SetUnit();
    }

    public void SetUnit()
    {
        unitLevel = Stats.LV;
        damage = Stats.DMG;
        MaxHP = Stats.HP;
        MaxVocalCords = Stats.VC;
        XPMaxValue = Stats.XP;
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
        CurrentVocalCords += amount;
        if (CurrentVocalCords > MaxVocalCords)
        {
            CurrentVocalCords = MaxVocalCords;
        }
    }

    public void VocalCords(int Vocal)
    {
        CurrentVocalCords -= Vocal;
        if (CurrentVocalCords <= 0)
        {
            CurrentVocalCords = 0;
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
            ExtraHP += 50;
            ExtraVC += 30;
            ExtraDMG += 13;
            ExtraXP = 20;
        }
        else if (unitLevel == 3)
        {
            MaxHP += 30;
            ExtraVC += 35;
            ExtraDMG += 5;
            ExtraXP = 70;
        }
        else if (unitLevel == 4)
        {
            ExtraHP += 80;
            MaxVocalCords += 15;
            ExtraDMG += 9;
            ExtraXP = 100;
        }
        else if (unitLevel == 5)
        {
            ExtraHP += 40;
            ExtraVC += 25;
            ExtraDMG += 16;
            ExtraXP = 140;
        }
        else if (unitLevel == 6)
        {
            ExtraHP += 120;
            ExtraVC += 55;
            ExtraDMG *= 2;
            ExtraXP = 200;
        }
        else if (unitLevel == 7)
        {
            ExtraHP += 40;
            ExtraVC += 20;
            ExtraDMG += 20;
            ExtraXP = 270;
        }
        else if (unitLevel == 8)
        {
            ExtraHP += 50;
            ExtraVC += 10;
            ExtraDMG += 1;
            ExtraXP = 340;
        }
        else if (unitLevel == 9)
        {
            ExtraHP += 120;
            ExtraVC += 40;
            ExtraDMG += 30;
            ExtraXP = 470;
        }
        else if (unitLevel == 10)
        {
            ExtraHP += 150;
            ExtraVC += 100;
            ExtraDMG += 60;
        }
    }
}