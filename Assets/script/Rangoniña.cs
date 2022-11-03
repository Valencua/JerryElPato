using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rangoniña : MonoBehaviour
{
    public GameObject diálogo;
    public GameObject misión;
    
    // Start is called before the first frame update
    void Start()
    {
        diálogo.GetComponent<Niña>().enabled = false;
        diálogo.SetActive(false);
        misión.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            diálogo.GetComponent<Niña>().enabled = true;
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
    }
}
