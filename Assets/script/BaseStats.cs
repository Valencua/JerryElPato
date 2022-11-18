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
}
