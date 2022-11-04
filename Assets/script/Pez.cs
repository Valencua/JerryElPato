using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Pez : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    public GameObject miniaturaJ; 
    public GameObject miniaturaP;
    private int index;
    public Animator pez;
    public GameObject coll;

        
    
    void Start()
    {

        pez.SetTrigger("Saliendo");
        textComponent.text = string.Empty;
        InicioDiálogo();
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
        if (index % 2 == 0)
        {
            miniaturaJ.gameObject.SetActive(false);
            miniaturaP.gameObject.SetActive(true);
            pez.SetBool("Hablando", true);
        }
        else
        {
            miniaturaJ.gameObject.SetActive(true);
            miniaturaP.gameObject.SetActive(false);
            pez.SetBool("Hablando", false);
        }
    }

    void InicioDiálogo()
    {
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
            pez.SetTrigger("Ocultarse");
            gameObject.SetActive(false);
            textComponent.gameObject.SetActive(false);
            Destroy(miniaturaP);
            Destroy(coll);
        }
    }
     
}

