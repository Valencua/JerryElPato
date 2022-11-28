using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyEnemy : MonoBehaviour
{
    GameManager Enemigo;
    Gansos ganso;


    private void Start()
    {
        ganso = GameObject.Find("EventSystem").GetComponent<Gansos>();

        if (GameManager.destruir [0] == false)
        {
            //ganso.movimiento = true;
            Destroy(GameObject.Find ("Gansochikito"));
            Destroy(GameObject.Find("Arbustos inicio"));
            GameObject.Find("Jerry").transform.position = LastLocation.lastPosition;
        }
        //else if (GameManager.destruir [1] == false)
        //{
         
        //}

    }

    

}