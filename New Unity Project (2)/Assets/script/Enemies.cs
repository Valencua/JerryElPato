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
    PolygonCollider2D colisión;

    private float movimientoX, movimientoY, movimientoXsinNegativo, movimientoYsinNegativo;

    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.Find("Jerry").transform;
    }
    void Update()
    {
    
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (colisión.CompareTag("Jerry"))
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, Time.deltaTime * speed);

        }
    }
    }

