using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemies : MonoBehaviour

{
    public float speed = 5f;
    Transform target;
    public float maxDistance = 50;
    private float distanceBtwPlayer;
    public PlayerControler playercontroler;
    public Animator thisAnim;
    public Animator anim;
    public int escena;
    public Vector3 movement;
    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.Find("Jerry").transform;
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            playercontroler.enabled = false;
            distanceBtwPlayer = Vector2.Distance(gameObject.transform.position, target.position);
            thisAnim.SetBool("Caminar", false);
            anim.SetBool("Caminar", true);
            if (target && distanceBtwPlayer > maxDistance)
            {
                
                movement = transform.position = Vector2.MoveTowards(transform.position, target.position, Time.deltaTime * speed);
                if (movement.y > 0)
                {
                    anim.SetInteger("Dirección", 0);
                    Debug.Log("Arriba");
                }
                else if (movement.y < 0)
                {
                    anim.SetInteger("Dirección", 2);
                    Debug.Log("Abajo");
                }
                else if (movement.x > 0)
                {
                    anim.SetInteger("Dirección", 1);
                    Debug.Log("Derecha");
                }
                else if (movement.x < 0)
                {
                    anim.SetInteger("Dirección", 3);
                    Debug.Log("Izquierda");
                }


            }
            else
            {
                SceneManager.LoadScene(escena);
            }
        }
    }
}




