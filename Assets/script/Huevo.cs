using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Huevo : MonoBehaviour
{
    public Rigidbody2D huevito;
    public Sprite[] sprites = new Sprite[8];
    private SpriteRenderer spriteRenderer;
    int i = 0;
    public GameObject jerry;
    public Animator Huevín;
    public GameObject click;
    

    void Start()
    {
        spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
       
    }


    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (i < 8)
            {
                spriteRenderer.sprite = sprites[i];
                i++;
            }
            else
            {
                
                Instantiate(jerry, this.transform.position, Quaternion.identity);
                huevito.gravityScale = 7;
                Destroy(click);
                Huevín.Play("Rodar");
                Destroy(this.gameObject);

            }
        }
    }
}
