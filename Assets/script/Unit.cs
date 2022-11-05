using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{

    public string unitName;
    public int unitLevel;

    public int damage;

    public int MaxHP;
    public int CurrentHP;

    public int MaxVocalCords;
    public int CurrentVocalCords;

    public int XPValue;
    public int XPMaxValue;

    GameObject UnitBattle;
    Unit ThisUnit;

    private void Start()
    {
        ThisUnit = this.gameObject.GetComponent<Unit>();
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

    private void Update()
    {
        UnitBattle = GameObject.Find("Jerry(Clone)");

        ThisUnit = UnitBattle.GetComponent<Unit>();

        if (XPValue >= 30 && unitLevel == 1)
        {
            unitLevel = 2;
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
            MaxVocalCords += 30;
            damage += 13;
            XPMaxValue = 50;
        }
        else if (unitLevel == 3)
        {
            MaxHP += 30;
            MaxVocalCords += 35;
            damage += 5;
            XPMaxValue = 100;
        }
        else if (unitLevel == 4)
        {
            MaxHP += 80;
            MaxVocalCords += 15;
            damage += 9;
            XPMaxValue = 130;
        }
        else if (unitLevel == 5)
        {
            MaxHP += 40;
            MaxVocalCords += 25;
            damage += 16;
            XPMaxValue = 170;
        }
        else if (unitLevel == 6)
        {
            MaxHP += 120;
            MaxVocalCords += 55;
            damage *= 2;
            XPMaxValue = 230;
        }
        else if (unitLevel == 7)
        {
            MaxHP += 40;
            MaxVocalCords += 20;
            damage += 20;
            XPMaxValue = 300;
        }
        else if (unitLevel == 8)
        {
            MaxHP += 50;
            MaxVocalCords += 10;
            damage += 1;
            XPMaxValue = 370;
        }
        else if (unitLevel == 9)
        {
            MaxHP += 120;
            MaxVocalCords += 40;
            damage += 30;
            XPMaxValue = 500;
        }
        else if (unitLevel == 10)
        {
            MaxHP += 150;
            MaxVocalCords += 100;
            damage += 60;
        }
    }
}