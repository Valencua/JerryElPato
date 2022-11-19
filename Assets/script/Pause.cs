using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject pausa;
    public bool SeVe;
    public PlayerControler playercontroler;
    public GameObject invscript;
    public bool clickeando;
    public bool menú = false;
    // Start is called before the first frame update
    void Start()
    {
        SeVe = false;
        pausa.SetActive(false);
    }

    // Update is called once per frame
   
    void Update()
    {
        if (clickeando == true  && menú == true)
        {
            SeVe = true;
        }
        else
        {
            SeVe = false;
        }
        if (Input.GetButtonDown("Cancel") && menú == false)
        {
            SeVe = !SeVe;
            
        }
        if (SeVe == true)
        {

            pausa.SetActive(true);
            playercontroler.enabled = false;
            invscript.SetActive(false);
        }
        else
        {

            pausa.SetActive(false);
            playercontroler.enabled = true;
            invscript.SetActive(true);
        }
    }
}
