using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Riñonera_activar : MonoBehaviour
{
    Inventario inv;

    void Update()
    {
        inv = FindObjectOfType<Inventario>();
    }


    public void Activar()
    {
        inv.riñonera = true;
        inv.Riñonera();
    }
}
