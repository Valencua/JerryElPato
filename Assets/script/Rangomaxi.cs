using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rangomaxi : MonoBehaviour
{
    public GameObject diálogo;
    public GameObject Jerry;
    public bool movimiento = true;
    public Maxi maxi;


    // Start is called before the first frame update
    void Start()
    {


        diálogo.GetComponent<Maxi>().enabled = false;
        diálogo.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (movimiento == false && diálogo == true)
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
        if (collision.CompareTag("Jerry"))
        {
            movimiento = false;
            diálogo.GetComponent<Maxi>().enabled = true;
            Jerry.GetComponent<PlayerControler>().enabled = false;
            diálogo.SetActive(true);


        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            diálogo.GetComponent<Maxi>().enabled = false;
            diálogo.SetActive(false);
        }
    }
}