using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HojaConJarabe : MonoBehaviour
{
    public Unit playerUnit;
    public BattleSystem Battle;
    public IsVisible Visible;
    public ItemHolder Hold;
    public GameObject playerHUD;
    public BattleHUD playerHUDscript;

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
        playerUnit = Battle.playerUnit;
        playerHUD = GameObject.Find("Player Stats");
        playerHUDscript = playerHUD.GetComponent<BattleHUD>();
        Hold = FindObjectOfType<ItemHolder>();
    }

    public IEnumerator HojaConJarabeCura()
    {
        Visible.inv.gameObject.SetActive(false);
        Visible.Visible = false;

        playerUnit.Heal(100);

        playerHUDscript.SetVC(playerUnit.CurrentVC);

        Battle.panel1.SetActive(true);
        Battle.panel2.SetActive(false);
        Battle.dialogueText1.text = "Jerry uso la Hoja con Jarabe";

        Battle.state = BattleState.ENEMYTURN;

        yield return new WaitForSeconds(2f);

        StartCoroutine(Battle.EnemyTurn());

        Destroy(this.gameObject);
    }
}
