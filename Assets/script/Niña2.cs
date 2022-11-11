using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Niña2 : MonoBehaviour
{
    // Start is called before the first frame update
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    public GameObject miniaturaJ;
    public GameObject miniaturaN;
    private int index;
    public GameObject coll;
    public GameObject misión;
    public Animator niña;
    public Rangoniña rangoniña;


    void Start()
    {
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
        if (index <= 2)
        {
            niña.SetTrigger("Hablando");
            miniaturaJ.gameObject.SetActive(false);
            miniaturaN.gameObject.SetActive(true);
        }
        else if (index == 3)
        {
            miniaturaJ.gameObject.SetActive(true);
            miniaturaN.gameObject.SetActive(false);
            niña.SetBool("Feliz", true);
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
            rangoniña.movimiento = true;
            rangoniña.diálogo2 = true;
            Destroy(rangoniña);
            Destroy(coll);
            Destroy(misión);
            Destroy(misión);
            Destroy(textComponent);
            Destroy(this.gameObject);
        }
    }
}
