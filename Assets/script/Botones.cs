using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Botones : MonoBehaviour
{
    Menú Menu;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void OnMouseDown()
    {
        if (coll.CompareTag("jugar"))
        {
            Menu.CambioEscena();
        }
    }
}
// Update is called once per frame
void Update()
    {
        
    }
}
