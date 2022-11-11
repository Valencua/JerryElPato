using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Niña : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    public GameObject miniaturaJ;
    public GameObject miniaturaN;
    private int index;
    public GameObject coll;
    public GameObject misión;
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
        if (index % 2 == 0)
        {
            miniaturaJ.gameObject.SetActive(false);
            miniaturaN.gameObject.SetActive(true);
        }
        else
        {
            miniaturaJ.gameObject.SetActive(true);
            miniaturaN.gameObject.SetActive(false);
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
            rangoniña.diálogo1 = false;
            Destroy(coll);
            misión.SetActive(true);
            Destroy(textComponent);
            Destroy(this.gameObject);
        }
    }

}