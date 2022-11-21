using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
public class Botón : MonoBehaviour
{
    public int escena;
    public GameObject cartel;
    public Animator máquina;
    public GameObject texto;
    public bool activando;
    public Rangoniña niña;
    public GameObject moneda;
    public Monedacanje monedacanje;
    public MáquinaGarra maquinadegarra;
    public GameObject cartel2;
    public GameObject textos;
    public Sprite oveja;
    public Image imagen;
    public Pause pausa;
    private bool info = false;
    private bool ajustes = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
    }
    public void Flechita ()
    {

            pausa.clickeando = false;
            pausa.SeVe = false;
            ajustes = false;
            pausa.SeVe2 = false;
            pausa.clickeando2 = false;
            info = false;
        
    }
    public void Info ()
    {
        info = true;
        pausa.clickeando2 = true;
    }
    public void Ajustes ()
    {
        ajustes = true;
        pausa.clickeando = true;
    }
    public void Play()
    {
        
        SceneManager.LoadScene(escena);
    }
    public void Quit()
    {
        Debug.Log("Quit");
    }
    public void Cerrar()
    {
        cartel2.SetActive(false);
        textos.SetActive(true);
        cartel.SetActive(false);
        texto.SetActive(true);
        
    }
    public void Intentando()
    {
        Debug.Log("Ejecutando");
        niña.botonActivado = true;
        cartel.SetActive(false);
        Destroy(texto);
        máquina.SetBool("Agarrando", true);
        imagen.sprite = oveja;
        Destroy(cartel);

    }
    public void Error()
    {
        Debug.Log("sinmoneda");
        textos.SetActive(false);
        cartel2.SetActive(true);

    }
    public void Intentar()
    {
        if (monedacanje.si)
        {
            Intentando();
        }
        else
        {
            Error();
        }

        
    }
}
