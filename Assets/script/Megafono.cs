using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Megafono : MonoBehaviour
{
    Unit playerUnit;
    Unit enemyUnit;
    BattleSystem Battle;
    BattleHUD enemyHUD;
    IsVisible Visible;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Visible = FindObjectOfType<IsVisible>();
        enemyUnit = Battle.EnemyGO.GetComponent<Unit>();
        playerUnit = Battle.PlayerGO.GetComponent<Unit>();
        Battle = FindObjectOfType<BattleSystem>();
        enemyHUD = FindObjectOfType<BattleHUD>();
        enemyHUD.SetHUD(enemyUnit);
    }

    public IEnumerator MegafonoBattle()
    {
        Visible.inv.gameObject.SetActive(false);
        Visible.Visible = false;
        Battle.panel1.SetActive(true);
        Battle.panel2.SetActive(false);
        bool IsDead = enemyUnit.TakeDamage(playerUnit.damage * 4);
        enemyHUD.SetHP(enemyUnit.CurrentHP);
        Battle.dialogueText1.text = playerUnit.unitName + " uso el megafono";
        
        if (IsDead)
        {
            Battle.state = BattleState.WON;
        }
        else
        {
            Battle.state = BattleState.ENEMYTURN;
        }
        yield return new WaitForSeconds(2f);

        if (Battle.state == BattleState.WON)
        {
            Battle.EndBattle();
        }
        else
        {
            Battle.EnemyTurn();
        }
    }
}
