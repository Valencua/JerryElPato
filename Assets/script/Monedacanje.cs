using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monedacanje : MonoBehaviour
{
    public GameObject Brillitos;
    public GameObject Moneda;
    public bool si;
    public GameObject texto;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            texto.SetActive(true);
            if (Input.GetButtonDown("E"))
            {
                Destroy(texto);
                Moneda.SetActive(true);
                si = true;
                Brillitos.SetActive(false);
            }
            else
            {
                si = false;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            texto.SetActive(false);
        }
    }
}
