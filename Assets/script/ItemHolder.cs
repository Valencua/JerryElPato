using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemHolder : MonoBehaviour
{
    public GameObject Mega;
    public Colliderinventario collision;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        collision = FindObjectOfType<Colliderinventario>();
    }

    public void ScriptHold()
    {
        Mega = collision.Mega;
    }
}
