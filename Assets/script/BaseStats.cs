using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseStats : MonoBehaviour
{
    public int HP = 100;
    public int VC = 100;
    public int XP = 30;
    public int DMG = 10;
    public int LV = 1;
    public int CurrentXP;


    public void AddXP(int xp)
    {
        CurrentXP += xp;
    }

    public void GainStats()
    {
        if (LV == 1)
        {
            XP = 30;
        }
        else if (LV == 2)
        {
            HP += 50;
            VC += 30;
            DMG += 13;
            XP = 20;
        }
        else if (LV == 3)
        {
            HP += 30;
            VC += 35;
            DMG += 5;
            XP = 70;
        }
        else if (LV == 4)
        {
            HP += 80;
            VC += 15;
            DMG += 9;
            XP = 100;
        }
        else if (LV == 5)
        {
            HP += 40;
            VC += 25;
            DMG += 13;
            XP = 140;
        }
        else if (LV == 6)
        {
            HP += 120;
            VC += 55;
            DMG *= 2;
            XP = 200;
        }
        else if (LV == 7)
        {
            HP += 40;
            VC += 20;
            DMG += 20;
            XP = 270;
        }
        else if (LV == 8)
        {
            HP += 50;
            VC += 10;
            DMG += 10;
            XP = 340;
        }
        else if (LV == 9)
        {
            HP += 120;
            VC += 40;
            DMG += 30;
            XP = 470;
        }
        else if (LV == 10)
        {
            HP += 150;
            VC += 100;
            DMG += 60;
        }
    }
}
