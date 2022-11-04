using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MáquinaGarra : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject texto;
    public Animator thisAnim;
    private bool Agarrar;
    public GameObject cartel;
    public bool ejecutando;

    void Start()
    {
        cartel.SetActive(false);
        Agarrar = false;
        texto.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Agarrar == true)
        {
            if (Input.GetButtonDown("E"))
            {
                cartel.SetActive(true);
                texto.SetActive(false);
                
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Jerry"))
        {
            texto.gameObject.SetActive(true);
            //Se puede agarrar
            Agarrar = true;
           
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            texto.gameObject.SetActive(false);
            //No se puede agarrar
            Agarrar = false;
        }
    }
    
}
