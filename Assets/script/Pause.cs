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
    public halcón halcon;
    // Start is called before the first frame update
    void Start()
    {
        SeVe = false;
        pausa.SetActive(false);
    }

    // Update is called once per frame

    void Update()
    {
        if (Input.GetButtonDown("Cancel") && menú == false)
        {
            SeVe = !SeVe;

        }
        else if (clickeando2 == true && menú == true)
        {
            SeVe2 = true;
        }

        else if (clickeando == true  && menú == true)
        {
            SeVe = true;
        }
        else if (clickeando2 == false && menú == true)
        {
            SeVe2 = false;
        }
        else if (clickeando == false && menú == true)
        {
            SeVe = false;
        }
        
        //
        //

        if (SeVe2 == true)
        {

            infoint.SetActive(true);
        }
        else if (SeVe == true)
        {
            Debug.Log("sedeberíaver");
            pausa.SetActive(true);
            playercontroler.enabled = false;
            invscript.SetActive(false);
        }
        if (SeVe2 == false)
        {
            Debug.Log("Nosedeberíaver");
            infoint.SetActive(false);
        }
        if (SeVe == false && halcon.dentro == false)
        {

            pausa.SetActive(false);
            playercontroler.enabled = true;
            invscript.SetActive(true);
        }
        
    }
}
