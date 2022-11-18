using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Final2 : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    private int index;
    public GameObject click;
    public GameObject texto;
    public bool menu;
    public bool no;

    void Start()
    {
        menu = false;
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
            menu = true;
            texto.SetActive(true);
            Destroy(click);
            no = true;
        }
    }
}