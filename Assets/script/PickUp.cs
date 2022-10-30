using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PickUp : MonoBehaviour
{
    public GameObject texto;
    
    // Start is called before the first frame update
    void Start()
    {
        texto.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            texto.gameObject.SetActive(true);
            
            //Se puede agarrar
        }
    }
   private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            texto.gameObject.SetActive(false);
            //No se puede agarrar
        }
    }
    }
