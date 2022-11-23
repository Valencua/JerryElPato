using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Bully1 : MonoBehaviour
{
    public GameObject coll;
    public PlayerControler playermove;
    public Animator gansos;
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    public GameObject miniaturaJ;
    public GameObject miniaturaGl;
    public GameObject miniaturaGc;
    public GameObject miniaturaGb;
    private int index;
    public GameObject arbustos;
    public Enemies enemies;
    public GameObject canvas;
    public Animator jerry;
    Bully1 bully1;
    // Start is called before the first frame update
    void Start()
    {
        playermove.enabled = false;
        if(textComponent) textComponent.text = string.Empty;
        InicioDiálogo();
    }

    // Update is called once per frame
    void Update()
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
            if (index == 0)
            {
                miniaturaGc.SetActive(true);
                //Jefe jefe, ¡mire! un nuevo extranjero
            }
            else if (index == 1)
            {
                miniaturaGc.SetActive(false);
                miniaturaGl.SetActive(true);
                //Sí sí, ya lo ví, ahora cállate
            }
            else if (index == 2)
            {
                miniaturaGl.SetActive(false);
                miniaturaGc.SetActive(true);
                //¡Como usted diga jefe!
            }
            else if (index == 3)
            {
                miniaturaGc.SetActive(false);
                miniaturaGl.SetActive(true);
                //Ahora sí, preparate para pelear contra-
            }
            else if (index == 4)
            {
                miniaturaGl.SetActive(false);
                miniaturaGb.SetActive(true);
                //Ah, ni había notado la presencia de aquel pato, ¿es un nuevo integrante?
                
            }
            else if (index == 5)
            {
                miniaturaGb.SetActive(false);
                // ...
                textSpeed = 1;
            }
            else if (index == 6)
            {
                miniaturaGb.SetActive(true);
                //Estoy equivocado, ¿verdad?
                textSpeed = 0.1f;
            }
            else if (index == 7)
            {
                miniaturaGb.SetActive(false);
                miniaturaGl.SetActive(true);
                //Como sea. ¡A pelear!
            }
        }
    }      
    void InicioDiálogo()
    {
        coll.SetActive(true);
        index = 0;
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
            coll.SetActive(false);
            playermove.enabled = true;
            jerry.enabled = true;
            enemies.enabled = true;
            Destroy(arbustos);
            Destroy(canvas);
            textComponent.gameObject.SetActive(false);
            bully1.enabled = false;
        }
    }
}
