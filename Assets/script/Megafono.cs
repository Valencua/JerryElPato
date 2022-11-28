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
    public ItemHolder Hold;
    
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var B = FindObjectOfType<BattleSystem>();
        if (B)
            Battle = B;
        Visible = FindObjectOfType<IsVisible>();
        enemyUnit = Battle.enemyUnit;
        playerUnit = Battle.playerUnit;
        enemyHUD = GameObject.Find("Enemy Stats");
        enemyHUDscript = enemyHUD.GetComponent<BattleHUD>();
        Hold = FindObjectOfType<ItemHolder>();
        //enemyHUD.SetHUD(enemyUnit);
    }

    public IEnumerator MegafonoBattle()
    {
        Visible.inv.gameObject.SetActive(false);
        Visible.Visible = false;
        Battle.panel1.SetActive(true);
        bool IsDead = enemyUnit.TakeDamage(playerUnit.DMG * 4);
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
