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
    public bool clickeando2;
    public bool SeVe2;
    public GameObject infoint;
    // Start is called before the first frame update
    void Start()
    {
        SeVe = false;
        pausa.SetActive(false);
    }

    // Update is called once per frame

    void Update()
    {
        if (clickeando2 == true && menú == true)
        {
            SeVe2 = true;
        }
        else
        {
            SeVe2 = false;
        }
        if (clickeando == true  && menú == true)
        {
            SeVe = true;
        }
        else
        {
            SeVe = false;
        }
        if (Input.GetButton("Cancel") && menú == false)
        {
            SeVe = !SeVe;
            
        }
        if (SeVe2 == true)
        {

            infoint.SetActive(true);
        }
        else
        {

            infoint.SetActive(false);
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
