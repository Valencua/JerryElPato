using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Maxi : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    private int index;
    public Rangomaxi rangomaxi;
    public Sprite sprite;
    public GameObject mohai;


    void Start()
    {
        if (this.enabled)
        { 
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
            Debug.Log("fin");
            mohai.GetComponent<SpriteRenderer>().sprite = sprite;
            rangomaxi.movimiento = true;
            Destroy(textComponent);
            Destroy(this.gameObject);
        }
    }

}