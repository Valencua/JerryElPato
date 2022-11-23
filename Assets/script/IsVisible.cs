using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class IsVisible : MonoBehaviour
{
    public GameObject inv;
    public bool Visible;
    PlayerControler Stop;

    private void Start()
    {
        Stop = FindObjectOfType<PlayerControler>();
        inv.gameObject.SetActive(false);
        Visible = false;
    }


    void Update()
    {

        if (Input.GetKeyDown(KeyCode.I))
        {
            inv.gameObject.SetActive(!inv.gameObject.activeInHierarchy);
            Visible = !Visible;
            Movement();
        }
    }

    void Movement()
    {
        if(Stop == true)
        {
            if (Visible == true)
            {
                Stop.enabled = false;
            }
            else if (Visible == false)
            {
                Stop.enabled = true;
            }
        }
    }
}
