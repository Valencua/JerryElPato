using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collarriba : MonoBehaviour
{
    public bool dirección;
    public PlayerControler playermove;
    public Bully bully;
    public GameObject canvas;
    private bool movimiento = true;
    public CircleCollider2D rango;
    // Start is called before the first frame update
    void Start()
    {
        bully.enabled = false;
        rango.enabled = false;
        dirección = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (movimiento == false)
        {
            playermove.enabled = false;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            movimiento = false;
            bully.enabled = true;
            canvas.SetActive(true);
            dirección = true;
        }
        
    }
}
