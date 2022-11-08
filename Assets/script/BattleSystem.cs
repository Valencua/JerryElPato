using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST, RUN }

public class BattleSystem : MonoBehaviour
{
    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public Transform playerSpawn;
    public Transform enemySpawn;

    public PlayerUnit playerUnit;
    public EnemyUnit enemyUnit;

    public BattleHUD playerHUD;
    public BattleHUD enemyHUD;

    public TextMeshProUGUI dialogueText1;
    public TextMeshProUGUI dialogueText2;
    public TextMeshProUGUI dialogueText3;

    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;
    public BattleState state;

    public CanvasInv CanvasInv;
    public Inventario Inv;
    public IsVisible Visible;
    public GameManager Enemigo;

    public int escenaCiudad;
    public int EscenaLoss;

    // Start is called before the first frame update
    void Start()
    {

        var C = FindObjectOfType<CanvasInv>();
        if (C)
        {
            CanvasInv = C;
        }

        var I = FindObjectOfType<Inventario>();
        if (I)
        {
            Inv = I;
        }

        var V = FindObjectOfType<IsVisible>();
        if (V)
        {
            Visible = V;
        }
        Enemigo = FindObjectOfType<GameManager>();
        state = BattleState.START;
        panel3.SetActive(false);
        panel2.SetActive(false);
        panel1.SetActive(true);
        StartCoroutine(SetupBattle());
    }

    IEnumerator SetupBattle()
    {
        GameObject PlayerGO;
        GameObject EnemyGO;

        PlayerGO = Instantiate(playerPrefab, playerSpawn);
        playerUnit = PlayerGO.GetComponent<PlayerUnit>();

        EnemyGO = Instantiate(enemyPrefab, enemySpawn);
        enemyUnit = EnemyGO.GetComponent<EnemyUnit>();

        dialogueText1.text = enemyUnit.unitName + " se acerca no sospechosamente";

        playerHUD.SetPlayerHUD(playerUnit);
        enemyHUD.SetEnemyHUD(enemyUnit);

        yield return new WaitForSeconds(2f);

        state = BattleState.PLAYERTURN;
        PlayerTurn();
    }

    public IEnumerator EndBattle()
    {
        if (state == BattleState.WON)
        {
            dialogueText1.text = "Ganaste la batalla";
            if (GameManager.destruir[0] == true)
            {
                playerUnit.XPValue += 30;
            }
            else
            {
                playerUnit.XPValue += enemyUnit.XPValue;
            }
        }
        else if (state == BattleState.LOST)
        {
            dialogueText1.text = "Perdiste...";
        }
        else if ( state == BattleState.RUN)
        {
            dialogueText1.text = "Escapaste de la pelea";
        }


        yield return new WaitForSeconds(2f);

        if (state == BattleState.WON)
        {
            
            if (CanvasInv == true)
            {
                DontDestroyOnLoad(CanvasInv);
            }
            DontDestroyOnLoad(playerSpawn);
            GameObject.Find("Gansochikito");
            if (GameObject.Find("Gansochikito") == true)
            {
                GameManager.destruir[0] = false;
            }
            SceneManager.LoadScene(escenaCiudad);
        }
        else if (state == BattleState.LOST)
        {
            SceneManager.LoadScene(EscenaLoss);
        }
        else if (state == BattleState.RUN)
        {

            if (CanvasInv == true)
            {
                DontDestroyOnLoad(CanvasInv);
            }
            DontDestroyOnLoad(playerUnit);
            SceneManager.LoadScene(escenaCiudad);
        }
    }

    public IEnumerator EnemyTurn()
    {
        dialogueText1.text = enemyUnit.unitName + " esta atacando";

        yield return new WaitForSeconds(1f);

        bool isDead = playerUnit.TakeDamage(enemyUnit.damage);

        playerHUD.SetHP(playerUnit.CurrentHP);

        yield return new WaitForSeconds(1f);

        if (isDead)
        {
            state = BattleState.LOST;
            StartCoroutine(EndBattle());
        }
        else
        {
            state = BattleState.PLAYERTURN;
            PlayerTurn();
        }
    }

    IEnumerator PlayerHeal()
    {
        playerUnit.Heal(playerUnit.damage + playerUnit.unitLevel);
        enemyUnit.TakeDamage(playerUnit.MaxVocalCords / 20);

        playerHUD.SetVC(playerUnit.CurrentVocalCords);
        enemyHUD.SetHP(enemyUnit.CurrentHP);

        if (enemyUnit.CurrentHP <= 0)
        {
            enemyUnit.CurrentHP = 1;
        }

        panel1.SetActive(true);
        panel2.SetActive(false);
        dialogueText1.text = "Desconcentraste al enemigo";

        state = BattleState.ENEMYTURN;

        yield return new WaitForSeconds(2f);

        StartCoroutine(EnemyTurn());
    }

    IEnumerator PlayerAttack1()
    {
        if (playerUnit.CurrentVocalCords >= 10)
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            bool isDead = enemyUnit.TakeDamage(playerUnit.damage);

            enemyHUD.SetHP(enemyUnit.CurrentHP);
            playerUnit.VocalCords(10);
            playerHUD.SetVC(playerUnit.CurrentVocalCords);

            dialogueText1.text = "El ataque fue exitoso";

            if (isDead)
            {
                state = BattleState.WON;
            }
            else
            {
                state = BattleState.ENEMYTURN;
            }
            yield return new WaitForSeconds(2f);


            if (state == BattleState.WON)
            {
                StartCoroutine(EndBattle());
            }
            else
            {
                StartCoroutine(EnemyTurn());
            }



        }
        else
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            dialogueText1.text = playerUnit.unitName + " no pudo atacar";
            yield return new WaitForSeconds(2f);
            state = BattleState.ENEMYTURN;
            StartCoroutine(EnemyTurn());
        }
    }

    IEnumerator PlayerAttack2()
    {
        if (playerUnit.CurrentVocalCords >= 7)
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            bool isDead = enemyUnit.TakeDamage(playerUnit.damage - 9);

            enemyHUD.SetHP(enemyUnit.CurrentHP);
            playerUnit.VocalCords(7);
            playerHUD.SetVC(playerUnit.CurrentVocalCords);

            dialogueText1.text = "El ataque fue exitoso";

            if (isDead)
            {
                state = BattleState.WON;
            }
            else
            {
                state = BattleState.ENEMYTURN;
            }
            yield return new WaitForSeconds(2f);


            if (state == BattleState.WON)
            {
                StartCoroutine(EndBattle());
            }
            else
            {
                StartCoroutine(EnemyTurn());
            }



        }
        else
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            dialogueText1.text = playerUnit.unitName + " no pudo atacar";
            yield return new WaitForSeconds(2f);
            state = BattleState.ENEMYTURN;
            StartCoroutine(EnemyTurn());
        }
    }

    IEnumerator PlayerAttack3()
    {
        if (playerUnit.CurrentVocalCords >= 18)
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            bool isDead = enemyUnit.TakeDamage(playerUnit.damage + 15);

            enemyHUD.SetHP(enemyUnit.CurrentHP);
            playerUnit.VocalCords(18);
            playerHUD.SetVC(playerUnit.CurrentVocalCords);

            dialogueText1.text = "El ataque fue exitoso";

            if (isDead)
            {
                state = BattleState.WON;
            }
            else
            {
                state = BattleState.ENEMYTURN;
            }
            yield return new WaitForSeconds(2f);


            if (state == BattleState.WON)
            {
                StartCoroutine(EndBattle());
            }
            else
            {
                StartCoroutine(EnemyTurn());
            }



        }
        else
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            dialogueText1.text = playerUnit.unitName + " no pudo atacar";
            yield return new WaitForSeconds(2f);
            state = BattleState.ENEMYTURN;
            StartCoroutine(EnemyTurn());
        }
    }

    IEnumerator PlayerAttack4()
    {
        if (playerUnit.CurrentVocalCords >= 25)
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            bool isDead = enemyUnit.TakeDamage(playerUnit.damage + 30);

            enemyHUD.SetHP(enemyUnit.CurrentHP);
            playerUnit.VocalCords(25);
            playerHUD.SetVC(playerUnit.CurrentVocalCords);

            dialogueText1.text = "El ataque fue exitoso";

            if (isDead)
            {
                state = BattleState.WON;
            }
            else
            {
                state = BattleState.ENEMYTURN;
            }
            yield return new WaitForSeconds(2f);


            if (state == BattleState.WON)
            {
                StartCoroutine(EndBattle());
            }
            else
            {
                StartCoroutine(EnemyTurn());
            }



        }
        else
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            dialogueText1.text = playerUnit.unitName + " no pudo atacar";
            yield return new WaitForSeconds(2f);
            state = BattleState.ENEMYTURN;
            StartCoroutine(EnemyTurn());
        }
    }

    IEnumerator PlayerFailedRun()
    {
        panel2.SetActive(false);
        panel1.SetActive(true);
        dialogueText1.text = "¡No se pudo escapar!";
        yield return new WaitForSeconds(2f);
        state = BattleState.ENEMYTURN;
        StartCoroutine(EnemyTurn());
    }

    void PlayerTurn()
    {
        panel1.SetActive(false);
        panel2.SetActive(true);
        dialogueText2.text = "Qué hará " + playerUnit.unitName;
    }

    public void OnAttackButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;
        panel2.SetActive(false);
        panel3.SetActive(true);
        dialogueText3.text = "Qué hará " + playerUnit.unitName;
    }

    public void OnHealButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        StartCoroutine(PlayerHeal());
    }
    public void AttackButton1()
    {
        if (state != BattleState.PLAYERTURN)
            return;
        StartCoroutine(PlayerAttack1());
    }
    public void AttackButton2()
    {
        if (state != BattleState.PLAYERTURN)
            return;
        StartCoroutine(PlayerAttack2());
    }
    public void AttackButton3()
    {
        if (state != BattleState.PLAYERTURN)
            return;
        StartCoroutine(PlayerAttack3());
    }
    public void AttackButton4()
    {
        if (state != BattleState.PLAYERTURN)
            return;
        StartCoroutine(PlayerAttack4());
    }
    public void OnRunButton()
    {
        if (playerUnit.CurrentHP > playerUnit.MaxHP * 0.75)
        {
            state = BattleState.RUN;
            panel2.SetActive(false);
            panel1.SetActive(true);
            StartCoroutine(EndBattle());
        }
        else if (playerUnit.CurrentHP < playerUnit.MaxHP * 0.75)
        {
            StartCoroutine(PlayerFailedRun());
        }
    }

    public void OnObjectButton()
    {
        if (state != BattleState.PLAYERTURN)
        {
            return;
        }
        else if (state == BattleState.PLAYERTURN)
        {
            Visible.inv.gameObject.SetActive(true);
            Visible.Visible = true;
            panel2.SetActive(false);
            Inv.InvCombate();
        }
    }

}