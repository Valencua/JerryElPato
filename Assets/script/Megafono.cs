using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Megafono : MonoBehaviour
{
    public Unit playerUnit;
    public Unit enemyUnit;
    public BattleSystem Battle;
    public GameObject enemyHUD;
    public BattleHUD enemyHUDscript;
    public IsVisible Visible;
    
    // Start is called before the first frame update
    void Start()
    {
        //var B = FindObjectOfType<BattleSystem>();
        //if(B)
        //    Battle = B;
    }

    // Update is called once per frame
    void Update()
    {
        Visible = FindObjectOfType<IsVisible>();
        Battle = FindObjectOfType<BattleSystem>();
        enemyUnit = Battle.enemyUnit;
        playerUnit = Battle.playerUnit;
        enemyHUD = GameObject.Find("Enemy Stats");
        enemyHUDscript = enemyHUD.GetComponent<BattleHUD>();
        //enemyHUD.SetHUD(enemyUnit);
    }

    public IEnumerator MegafonoBattle()
    {
        Visible.inv.gameObject.SetActive(false);
        Visible.Visible = false;
        Battle.panel1.SetActive(true);
        bool IsDead = enemyUnit.TakeDamage(playerUnit.damage * 4);
        enemyHUDscript.SetHP(enemyUnit.CurrentHP);
        Battle.dialogueText1.text = playerUnit.unitName + " uso el megafono";
        Debug.Log(playerUnit.unitName + " uso el megafono");
        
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
            StartCoroutine(Battle.EndBattle());
        }
        else
        {
            StartCoroutine(Battle.EnemyTurn());
        }
    }
}
