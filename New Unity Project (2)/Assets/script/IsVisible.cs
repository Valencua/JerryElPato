using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class IsVisible : MonoBehaviour
{
    public GameObject inv;

    private void Start()
    {
        inv.gameObject.SetActive(false);
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.E))
        {
            inv.gameObject.SetActive(!inv.gameObject.activeInHierarchy);
        }

    }
}
