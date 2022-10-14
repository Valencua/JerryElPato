using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemies : MonoBehaviour

{
    public float speed = 5f;
    Transform target;
    public float maxDistance = 50;
    private float distanceBtwPlayer;
    public Animator thisAnim;

    private float movimientoX, movimientoY, movimientoXsinNegativo, movimientoYsinNegativo;

    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.Find("Jerry").transform;
    }

    private void FixedUpdate()
    {
        distanceBtwPlayer = Vector2.Distance(gameObject.transform.position, target.position);
        if (target && distanceBtwPlayer > maxDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, Time.deltaTime * speed);
            thisAnim.SetBool("Caminando", true);
        }
        else
        {
            thisAnim.SetBool("Caminando", false);
        }

        movimientoX = target.position.x - transform.position.x;
        movimientoY = target.position.y - transform.position.y;

        movimientoXsinNegativo = movimientoX;
        movimientoYsinNegativo = movimientoY;
        if(movimientoX < 0)
        {
            movimientoXsinNegativo *= -1;
        }
        if(movimientoY < 0)
        {
            movimientoYsinNegativo *= -1;
        }

        if(movimientoY > 0 && movimientoYsinNegativo > movimientoXsinNegativo)
        {
            thisAnim.SetInteger("Direción", 0); //Arriba
            Debug.Log("Ganso arriba");
        }
        if(movimientoY < 0 && movimientoYsinNegativo > movimientoXsinNegativo)
        {
            thisAnim.SetInteger("Dirección", 2); //Abajo
            Debug.Log("Ganso abajo");
        }
        if(movimientoX > 0 && movimientoXsinNegativo > movimientoYsinNegativo)
        {
            thisAnim.SetInteger("Dirección", 1); //Derecha
            Debug.Log("Ganso a la derecha");
        }
        if(movimientoX < 0 && movimientoXsinNegativo > movimientoYsinNegativo)
        {
            thisAnim.SetInteger("Dirección", 3); //Izquierda
            Debug.Log("Ganso a la izquierda");
        }
    } 
    }

