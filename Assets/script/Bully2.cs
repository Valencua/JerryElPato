using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Bully2 : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    public GameObject miniaturaJ;
    public GameObject miniaturaGl;
    public GameObject miniaturaGb;
    public GameObject miniaturaGc;
    public GameObject miniaturaC;
    private int index;
    public Animator gansos;
    public SpriteRenderer coipo;
    public Sprite coipolibre;


    void Start()
    {

        coipo.sprite = coipolibre; //Ya no tiene la red
        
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
        if (index == 0)
        {
            miniaturaGc.SetActive(true);
            //¡¿Cómo hizo eso?!
        }
        if (index == 1)
        {
            miniaturaGc.SetActive(false);
            miniaturaGb.SetActive(true);
            //¡Cuanto potencial!
        }
        if (index == 2)
        {
            miniaturaGb.SetActive(false);
            miniaturaGl.SetActive(true);
            //Me rehuso a quedarme un segundo más, nos largamos.
        }
        if (index == 3)
        {
            textSpeed = 1;
            miniaturaGl.SetActive(false);
            miniaturaJ.SetActive(true);
            // ...
            gansos.Play("gansoshuyendo");
            //index 4 ¡Cuack!
        }
        if (index == 4)
        {
            textSpeed = 0.1f;
        }
        if (index == 5)
        {
            miniaturaJ.SetActive(false);
            miniaturaC.SetActive(true);
            textComponent.fontSize = 24;
            //¡¿Señor Carpincho?! Cómo te atreves a confundirme con un carpincho… ¡Tú! ¡Tú! 
            //¡Pato simplucho!
        }
        if (index == 7)
        {
            miniaturaC.SetActive(false);
            miniaturaJ.SetActive(true);
            //Cuack...
        }
        if (index == 8)
        {
            miniaturaJ.SetActive(false);
            miniaturaC.SetActive(true);
            //Cierto, me has salvado, mis sinceras disculpas. Aún así, no vuelvas a llamarme carpincho, D E T E S T O que me confundan constantemente con uno de su especie.
            //Me presento, yo soy un coipo, y he de decir que estoy orgulloso de ello.
            //De igual manera, no sé si te sirva esta información, pero si sigues subiendo, te encontraras con salones para fiestas infantiles, allí suelen olvidar muchas cosas.
            //Aah, que recuerdos, en aquellos tiempos solía pasar tiempo con la tía Tota y el tío Toto. Bueno, suerte patito.

        }
        if (index == 12)
        {
            miniaturaC.SetActive(false);
            miniaturaJ.SetActive(true);
            //Cuack cuack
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
            gameObject.SetActive(false);
            textComponent.gameObject.SetActive(false);
        }
    }

}