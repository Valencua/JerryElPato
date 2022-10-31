using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pez : MonoBehaviour
{
private Animator thisAnim;
public GameObject dialogo1;
public GameObject dialogo2;
public GameObject dialogo3;
public GameObject dialogo4;
public GameObject dialogo5;
public GameObject dialogo6;
public GameObject dialogo7;
public GameObject caja;
private bool Hablando;
private bool texto2;
private bool texto3;
private bool texto4;
private bool texto5;
private bool texto6;
private bool texto7;
private bool cerrar;
public PlayerControler player;
public Animator playeranim;

void Start()
{
    Hablando = false;
    dialogo1.gameObject.SetActive(false);
    caja.gameObject.SetActive(false);
    
}

// Update is called once per frame
void Update()
{
    if (Hablando == true)
    {
            dialogo1.gameObject.SetActive(true);
            caja.gameObject.SetActive(true);
            texto2 = true;
            player.enabled = false;
            playeranim.enabled = false;
        if (Input.GetButtonDown("Fire1") && texto2)
        {
            texto3 = true;
            dialogo1.gameObject.SetActive(false);
            dialogo2.gameObject.SetActive(true);
            if (Input.GetButtonDown("Fire1") && texto3)
                {
                    dialogo2.gameObject.SetActive(false);
                    dialogo3.gameObject.SetActive(true);
                    texto4 = true;
                    if (Input.GetButtonDown("Fire1") && texto4)
                    {
                        dialogo3.gameObject.SetActive(false);
                        dialogo4.gameObject.SetActive(true);
                        texto5 = true;
                        if (Input.GetButtonDown("Fire1") && texto5)
                        {
                            dialogo4.gameObject.SetActive(false);
                            dialogo5.gameObject.SetActive(true);
                            texto6 = true;
                            if (Input.GetButtonDown("Fire1") && texto6)
                            {
                                dialogo5.gameObject.SetActive(false);
                                dialogo6.gameObject.SetActive(true);
                                texto7 = true;
                                if (Input.GetButtonDown("Fire1") && texto7)
                                {
                                    dialogo6.gameObject.SetActive(false);
                                    dialogo7.gameObject.SetActive(true);
                                    cerrar = true;
                                    if (Input.GetButtonDown("Fire1") && cerrar)
                                    {
                                        dialogo7.gameObject.SetActive(false);
                                        player.enabled = true;
                                    }
                                }
                            }
                        }
                    }
                }
        }
    }
}
void OnTriggerEnter2D(Collider2D collision)
{

    if (collision.CompareTag("Jerry"))
    {
        //Se puede agarrar
        Hablando = true;

    }
}
private void OnTriggerExit2D(Collider2D collision)
{
    if (collision.CompareTag("Jerry"))
    {
        //No se puede agarrar
        Hablando = false;
    }
}
}
