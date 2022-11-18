using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Bully : MonoBehaviour
{
    public GameObject miniaturaC;
    public GameObject miniaturaGl;
    public GameObject miniaturaGc;
    public GameObject miniaturaGb;
    public GameObject miniaturaJ;
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    private int index;
    public Animator gansos;
    public SpriteRenderer spriteRenderer;
    public Sprite mirandoarriba;
    public Sprite mirandoabajo;
    public Sprite mirandoderecha;
    public Enemies enemies;
    public CircleCollider2D rango;
    public Coipo coipo;
    public BoxCollider2D patas;
    public GameObject arbustos;
    public collderecha collderecha;
    public collabajo collabajo;
    public collarriba collarriba;
    public Animator player;
    // Start is called before the first frame update
    void Start()
    {
        player.enabled = false;
        gansos.enabled = false;
        if (this.enabled)
        {
            Debug.Log("Sinmovimiento");

            textComponent.text = string.Empty;
            InicioDiálogo();

        }
    }

    private void Update()
    {

        if (Input.GetButtonDown("Fire1"))
        {
            
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
        if (index == 0)
        {
            miniaturaGl.SetActive(true);
        }
        else if (index == 1)
        {
            miniaturaGl.SetActive(false);
            miniaturaC.SetActive(true);
            textSpeed = 0.1f;
        }
        else if (index == 2)
        {
            miniaturaC.SetActive(false);
            miniaturaGc.SetActive(true);
            textSpeed = 0.01f;
        }
        else if (index == 3)
        {
            miniaturaGc.SetActive(false);
            miniaturaJ.SetActive(true);
            textSpeed = 0.1f;
        }
        else if (index == 4)
        {
            miniaturaJ.SetActive(false);
            miniaturaGb.SetActive(true);
            if (collarriba.dirección == 0)
            {
                Debug.Log("arriba");
                spriteRenderer.sprite = mirandoarriba;
            }
            else if (collabajo.dirección == 2)
            {
                Debug.Log("abajo");
                spriteRenderer.sprite = mirandoabajo;   
            }
            else if (collderecha.dirección == 1)
            {
                Debug.Log("derecha");
                spriteRenderer.sprite = mirandoderecha;
            }


        }
        else if (index == 5)
        {
            miniaturaGb.SetActive(false);
            miniaturaGl.SetActive(true);
            
        }
        else if (index == 6)
        {
            miniaturaGl.SetActive(false);
            miniaturaGc.SetActive(true);
            textSpeed = 0.1f;
        }
        else if (index == 7)
        {
            miniaturaGc.SetActive(false);
            miniaturaGl.SetActive(true);
            textSpeed = 1;
        }
        
    }
    void InicioDiálogo()
    {
        Debug.Log("#funcionamiento")
;        index = 0;
        StartCoroutine(Line());

    }

    IEnumerator Line()
    {

        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }
    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(Line());

        }
        else
        {
            player.enabled = true;
            gansos.enabled = true;
            Destroy(arbustos);
            Destroy(patas);
            rango.enabled = true;
            enemies.enabled = true;
            Destroy(textComponent);
            Destroy(this.gameObject);
        }
    }

}
