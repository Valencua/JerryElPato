using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Botón : MonoBehaviour
{
    public int escena;
    public GameObject cartel;
    public Animator máquina;
    public GameObject texto;
    public bool activando;
    public Rangoniña niña;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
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
        cartel.SetActive(false);
        texto.SetActive(true);
    }
    public void Intentar()
    {
        Debug.Log("Ejecutando");
        niña.botonActivado = true;
        cartel.SetActive(false);
        Destroy(texto);
         máquina.SetBool("Agarrando", true);
        Destroy(cartel);
    }
}
