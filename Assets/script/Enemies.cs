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
    public LastLocation posicion;

    // Start is called before the first frame update
    void Start()
    {
        Hold = FindObjectOfType<ItemHolder>();
        inv = FindObjectOfType<CanvasInv>();
        anim.SetBool("Caminando", false);
        target = GameObject.Find("Jerry").transform;
        posicion = GameObject.Find("Location").GetComponent<LastLocation>();
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            anim.SetBool("Caminando", true);
            if (playercontroler.enabled == true)
            {
                anim.SetInteger("Dirección", caminando);
                //Iniciar animación
            }
            playercontroler.enabled = false;
            distanceBtwPlayer = Vector2.Distance(gameObject.transform.position, target.position);

            if (target && distanceBtwPlayer > maxDistance)
            {
                Debug.Log("Aún no");
                movement = transform.position = Vector2.MoveTowards(transform.position, target.position, Time.deltaTime * speed);


            }
            else
            {
                Debug.Log("Ya");
                DontDestroyOnLoad(GameObject.Find("CanvasInv"));
                if (Hold.Item1 == true)
                {
                    DontDestroyOnLoad(Hold.Item1);
                    if (Hold.Item2 == true)
                    {
                        DontDestroyOnLoad(Hold.Item2);
                        if (Hold.Item3 == true)
                        {
                            DontDestroyOnLoad(Hold.Item3);
                            if (Hold.Item4 == true)
                            {
                                DontDestroyOnLoad(Hold.Item4);
                            }
                        }
                    }
                }
                posicion.Locate();
                SceneManager.LoadScene(escena);
            }
        }
    }
}




