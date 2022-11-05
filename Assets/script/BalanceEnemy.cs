using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalanceEnemy : MonoBehaviour
{
    public Unit BalanceReference;
    public Unit Balance;
    public GameObject Jerry;
    public GameObject Enemy;

    void Update()
    {
        Jerry = GameObject.Find("Jerry");
        BalanceReference = Jerry.GetComponent<Unit>();
        Enemy = this.gameObject;
        Balance = Enemy.GetComponent<Unit>();

        if (BalanceReference.unitLevel == 2)
        {
            Balance.MaxHP += 50;
            Balance.damage += 13;
            Balance.XPValue += 5;
        }
        else if (BalanceReference.unitLevel == 3)
        {
            Balance.MaxHP += 30;
            Balance.damage += 5;
            Balance.XPValue = 30;
        }
        else if (BalanceReference.unitLevel == 4)
        {
            Balance.MaxHP += 80;
            Balance.damage += 9;
            Balance.XPValue += 5;
        }
        else if (BalanceReference.unitLevel == 5)
        {
            Balance.MaxHP += 40;
            Balance.damage += 16;
            Balance.XPValue += 5;
        }
        else if (BalanceReference.unitLevel == 6)
        {
            Balance. MaxHP += 120;
            Balance.damage *= 2;
            Balance.XPValue += 10;
        }
        else if (BalanceReference.unitLevel == 7)
        {
            Balance.MaxHP += 40;
            Balance.damage += 20;
            Balance.XPValue += 10;
        }
        else if (BalanceReference.unitLevel == 8)
        {
            Balance.MaxHP += 50;
            Balance.damage += 18;
            Balance.XPValue = 20;
        }
        else if (BalanceReference.unitLevel == 9)
        {
            Balance.MaxHP += 120;
            Balance.damage += 30;
            Balance.XPValue = 50;
        }
        else if (BalanceReference.unitLevel == 10)
        {
            Balance.MaxHP += 150;
            Balance.damage += 60;
            Balance.XPValue = 0;
        }
    }
}
