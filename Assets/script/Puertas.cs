using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Puertas : MonoBehaviour
{
    public int escena;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            if (Input.GetButtonDown("E"))
            {
                SceneManager.LoadScene(escena);
            }
           
        }
    }
}

