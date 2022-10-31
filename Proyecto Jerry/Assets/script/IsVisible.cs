using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class IsVisible : MonoBehaviour
{
    public GameObject inv;
    public bool Visible;

    private void Start()
    {
        inv.gameObject.SetActive(false);
        Visible = false;
    }


    void Update()
    {

        if (Input.GetKeyDown(KeyCode.I))
        {
            inv.gameObject.SetActive(!inv.gameObject.activeInHierarchy);
            Visible = !Visible;
        }

    }
}
