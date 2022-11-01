using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menú : MonoBehaviour
{
    public BoxCollider2D jugar;
    public BoxCollider2D cargar;
    public BoxCollider2D salir;
    Botones collision;
    public GameObject botonJugar;
    public int escena;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        collision = FindObjectOfType<Botones>();
    }
    public void CambioEscena()
    {
        SceneManager.LoadScene(escena);
    }
        

