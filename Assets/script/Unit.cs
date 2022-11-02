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

    //public bool Death = false;

    //private void Update()
    //{
    //    if(Death == true)
    //    {
    //        Destroy.this;
    //    }
    //}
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



}