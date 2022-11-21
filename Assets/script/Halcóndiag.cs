using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Halcóndiag : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    private int index;
    public GameObject miniaturaJ;
    public GameObject miniaturaH;
    public Animator halcon;
    // Start is called before the first frame update
    void Start()
    {
        if (this.enabled)
        {
            textComponent.text = string.Empty;
            InicioDiálogo();

        }
    }

    // Update is called once per frame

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
            miniaturaH.SetActive(true);
            //Vaya vaya, pero qué tenemos aquí
            //¿Un pequeño intruso queriendo librarse? No te la dejaré tan fácil.
        }
        if (index == 2)
        {
            halcon.SetTrigger("quieto");
            miniaturaH.SetActive(false);
            miniaturaJ.SetActive(true);
            //¡Cuack!
        }
        if (index == 3)
        {
            miniaturaJ.SetActive(false);
            miniaturaH.SetActive(true);
            //¡Menos charla y más acción!
            //Tendrás que pasar por encima de mi antes de poder salir
            //combate
        }
        
    }
    void InicioDiálogo()
        {
            Debug.Log("#funcionamiento")
            ; index = 0;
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
            halcon.SetTrigger("acechando");
            //debería llevar a la escena



            Destroy(textComponent);
            Destroy(this.gameObject);
            }
    }
}