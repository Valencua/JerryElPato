using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyEnemy : MonoBehaviour
{
    GameManager Enemigo;
    Enemies ganso;

    private void Start()
    {
        ganso = GameObject.Find("Gansochikito").GetComponent<Enemies>();

        if (GameManager.destruir [0] == false)
        {
            Destroy(ganso);
            Destroy(GameObject.Find ("Gansochikito"));
            Destroy(GameObject.Find("Arbustos inicio"));
            GameObject.Find("Jerry").transform.position = LastLocation.lastPosition;
        }
        //else if (GameManager.destruir [1] == false)
        //{
         
        //}

    }

    

}