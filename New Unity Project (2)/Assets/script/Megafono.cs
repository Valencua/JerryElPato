using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Megafono : MonoBehaviour
{
    Unit playerUnit;
    Unit enemyUnit;
    BattleSystem Battle;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator MegafonoBattle()
    {
        Battle.isDead enemyUnit.TakeDamage(playerUnit.damage * 2); 
    }
}
