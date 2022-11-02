using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public int caminando;
    public CanvasInv inv;
    public ItemHolder Hold;
    // Start is called before the first frame update
    void Start()
    {
        Hold = FindObjectOfType<ItemHolder>();
        inv = FindObjectOfType<CanvasInv>();
        anim.SetBool("Caminando", false);
        target = GameObject.Find("Jerry").transform;
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            anim.SetBool("Caminando", true);
            if (playercontroler.enabled == true)
            {
                anim.SetInteger("Dirección", caminando);
                thisAnim.Play("QuietoFrente");
                //Iniciar animación
            }
            playercontroler.enabled = false;
            distanceBtwPlayer = Vector2.Distance(gameObject.transform.position, target.position);

            if (target && distanceBtwPlayer > maxDistance)
            {

                movement = transform.position = Vector2.MoveTowards(transform.position, target.position, Time.deltaTime * speed);


            }
            else
            {
                DontDestroyOnLoad(inv);
                if (Hold.Mega == true)
                {
                    DontDestroyOnLoad(Hold.Mega);
                }
                
                SceneManager.LoadScene(escena);
            }
        }
    }
}




