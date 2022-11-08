using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyUnit : MonoBehaviour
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

    public PlayerUnit BalanceReference;
    public GameObject Jerry;

    public bool TakeDamage(int dmg)
    {
        CurrentHP -= dmg;

        if (CurrentHP <= 0)
            return true;
        else
            return false;
    }

    void Update()
    {
        Jerry = GameObject.Find("Jerry");
        BalanceReference = Jerry.GetComponent<PlayerUnit>();
        Balancing();
    }

    public void Balancing()
    {
        if (BalanceReference.unitLevel == 2)
        {
            MaxHP += 50;
            damage += 13;
            XPValue += 5;
        }
        else if (BalanceReference.unitLevel == 3)
        {
            MaxHP += 30;
            damage += 5;
            XPValue = 30;
        }
        else if (BalanceReference.unitLevel == 4)
        {
            MaxHP += 80;
            damage += 9;
            XPValue += 5;
        }
        else if (BalanceReference.unitLevel == 5)
        {
            MaxHP += 40;
            damage += 16;
            XPValue += 5;
        }
        else if (BalanceReference.unitLevel == 6)
        {
            MaxHP += 120;
            damage *= 2;
            XPValue += 10;
        }
        else if (BalanceReference.unitLevel == 7)
        {
            MaxHP += 40;
            damage += 20;
            XPValue += 10;
        }
        else if (BalanceReference.unitLevel == 8)
        {
            MaxHP += 50;
            damage += 18;
            XPValue = 20;
        }
        else if (BalanceReference.unitLevel == 9)
        {
            MaxHP += 120;
            damage += 30;
            XPValue = 50;
        }
        else if (BalanceReference.unitLevel == 10)
        {
            MaxHP += 150;
            damage += 60;
            XPValue = 0;
        }
    }




}
