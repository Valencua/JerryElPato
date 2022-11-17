using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coipo : MonoBehaviour
{
    public PlayerControler playermove;
    public Bully bully;
    public GameObject canvas;
    private bool movimiento = true;
    public CircleCollider2D rango;
    public Collider2D collarriba;
    public Collider2D collabajo;
    public Collider2D collderecha;
    public int dirección;
    // Start is called before the first frame update
    void Start()
    {
        bully.enabled = false;
        rango.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (movimiento == false)
        {
            playermove.enabled = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            movimiento = false;
            Debug.Log("Dentro");
                    if (collarriba.CompareTag("Jerry"))
                    {
                        Debug.Log("Arriba");
                        dirección = 0;
                    }
                    else if (collabajo.CompareTag("Jerry"))
                    {
                Debug.Log("Abajo");
                        dirección = 2;
                    }
                    else if (collderecha.CompareTag("Jerry"))
                    {
                Debug.Log("Derecha");
                dirección = 1;
                    }
            bully.enabled = true;
            canvas.SetActive(true);
        }
            
            

        }
    }
