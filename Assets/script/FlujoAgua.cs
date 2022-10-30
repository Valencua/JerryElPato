using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlujoAgua : MonoBehaviour
{
    private Animator anim;
    private PlayerControler controller;
    public Collider2D collider;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!anim)
        {
            anim = GameObject.FindGameObjectWithTag("Jerry").GetComponent<Animator>();
        }
        if (!controller)
        {
            controller = GameObject.FindGameObjectWithTag("Jerry").GetComponent<PlayerControler>();
        }
    } 
     void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            anim.SetTrigger("Tambaleando");
            StartCoroutine("jerryCayendo");
            
            
        }
    }

    IEnumerator jerryCayendo()
    {
        controller.tambaleandose = true;
        yield return new WaitForSeconds(1f);
        controller.tambaleandose = false;
        controller.cayendoAlAgua = true;
        controller.estaEnElAgua = true;

        yield return new WaitForSeconds(1f);
        controller.cayendoAlAgua = false;
        collider.enabled = true;
    }
}
