using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gansos : MonoBehaviour
{
    public Animator jerry;
    public GameObject canvas;
    public PlayerControler playermove;
    public Bully1 bully1;
    public Animator gansos;
    public bool movimiento = true;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (movimiento == false)
        {
            jerry.enabled = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            movimiento = false;
            gansos.SetBool("atacando", true);
            canvas.SetActive(true);
            playermove.enabled = false;
            Debug.Log("Nope");
            bully1.enabled = true;
        }
    }
    
}
