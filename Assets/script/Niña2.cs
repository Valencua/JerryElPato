using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Niña2 : MonoBehaviour
{
    public bool activo;
    public Botón boton;
    // Start is called before the first frame update
    void Start()
    {
        activo = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (boton.activando)
        {
            activo = true;
        }
    }
}
