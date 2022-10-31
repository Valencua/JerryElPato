using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Diálogo : MonoBehaviour
{
    public GameObject dialogo;
    public GameObject caja;
    public GameObject texto;
    private bool Agarrar;
    private bool cerrar;
    public PlayerControler player;
    public Animator playeranim;

    void Start()
    {
        Agarrar = false;
        dialogo.gameObject.SetActive(false);
        caja.gameObject.SetActive(false);
        texto.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Agarrar == true)
        {
            if (Input.GetButtonDown("E"))
            {

                dialogo.gameObject.SetActive(true);
                caja.gameObject.SetActive(true);
                cerrar = true;
                player.enabled = false;
                player.enabled = false;
            }
            if (Input.GetButtonDown("Fire1") && cerrar)
            {
                Debug.Log("Debería andar");
                dialogo.gameObject.SetActive(false);
                caja.gameObject.SetActive(false);
                player.enabled = true;
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Jerry"))
        {
            //Se puede agarrar
            Agarrar = true;
            texto.gameObject.SetActive(true);

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            //No se puede agarrar
            Agarrar = false;
            texto.gameObject.SetActive(false);
        }
    }
}
