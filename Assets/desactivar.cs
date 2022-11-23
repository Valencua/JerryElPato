using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class desactivar : MonoBehaviour
{
    public Bully1 Bully;
    
    // Start is called before the first frame update
    void Start()
    {
        Bully = FindObjectOfType<Bully1>();

        Bully.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
