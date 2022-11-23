using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControler : MonoBehaviour
{
    Vector3 heading;
    public float moveSpeed = 4f;
    public bool tambaleandose;
    public bool cayendoAlAgua;
    public bool estaEnElAgua;
    public AudioClip audio;
    public AudioSource source;
    public halcón halcon;


    Animator thisAnim;
    float LastX, LastY;
    // Start is called before the first frame update
    void Start()
    {
        thisAnim = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (halcon.dentro)
        {
            this.gameObject.GetComponent<PlayerControler>().enabled = false;
        }
        if (!tambaleandose)
        {
            Move();
        }
        if (cayendoAlAgua)
        {
            Vector3 cayendo = Vector3.down * moveSpeed * Time.deltaTime;
            transform.position += cayendo;
        }

        void Move()
        {
            Vector3 Jerryderecha = Vector3.right * moveSpeed * Time.deltaTime * Input.GetAxis("Horizontal");
            Vector3 Atrás = Vector3.up * moveSpeed * Time.deltaTime * Input.GetAxis("Vertical");

            Vector3 heading = Vector3.Normalize(Jerryderecha + Atrás);

            if (!estaEnElAgua)
            {
                transform.position += Jerryderecha;

            }
            else
            {
                Vector3 flujo = Vector3.left * moveSpeed * Time.deltaTime;
                transform.position += flujo;
            }
            transform.position += Atrás;

            UpdateAnimation(heading);

        }
       
        void UpdateAnimation(Vector3 dir)
        {
            if (dir.x == 0f && dir.y == 0f)
            {
                thisAnim.SetFloat("LastDirX", LastX);
                thisAnim.SetFloat("LastDirY", LastY);
                thisAnim.SetBool("Caminar", false);

            }
            else
            {
                LastX = dir.x;
                LastY = dir.y;
                thisAnim.SetBool("Caminar", true);
            }
            thisAnim.SetFloat("DirX", dir.x);
            thisAnim.SetFloat("DirY", dir.y);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Agua"))
        {
            source.PlayOneShot(audio);
            thisAnim.Play("Chapoteando");
        }

    }
}
    



