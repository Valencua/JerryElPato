using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rangoniña : MonoBehaviour
{
    public GameObject diálogo;
    public GameObject misión;
    public GameObject cajadiálogo2;
    public Botón boton;
    private bool activo;
    public bool botonActivado;
    public GameObject Jerry;
    public bool movimiento = true;
    public Niña niña;
    public Niña2 niña2;
    public bool diálogo1 = true;
    public bool diálogo2 = false;

    // Start is called before the first frame update
    void Start()
    {
        
        
        diálogo.GetComponent<Niña>().enabled = false;
        cajadiálogo2.GetComponent<Niña2>().enabled = false;
        diálogo.SetActive(false);
        misión.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (botonActivado)
        {
            Debug.Log("deberíaactivarse");
            activo = true;
            
        }
        if (movimiento == false && diálogo == true || diálogo2 == true)
        {
            Jerry.GetComponent<PlayerControler>().enabled = false;
        }
        else if (movimiento == true)
        {
            Jerry.GetComponent<PlayerControler>().enabled = true;
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry") && activo)
        {
            diálogo2 = true;
            Debug.Log("activado");
            movimiento = false;
            cajadiálogo2.GetComponent<Niña2>().enabled = true;
            cajadiálogo2.SetActive(true);

            
        }
        if (collision.CompareTag("Jerry"))
        {
            movimiento = false;
            diálogo.GetComponent<Niña>().enabled = true;
            Jerry.GetComponent<PlayerControler>().enabled = false;
            diálogo.SetActive(true);
          

        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            diálogo.GetComponent<Niña>().enabled = false;
            diálogo.SetActive(false);
        }
        else if (collision.CompareTag("Jerry") && activo)
        {
            Debug.Log("activado");
            cajadiálogo2.GetComponent<Niña2>().enabled = false;
            cajadiálogo2.SetActive(false);
        }
    }
}
