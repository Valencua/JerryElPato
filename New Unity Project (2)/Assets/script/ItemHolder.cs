using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemHolder : MonoBehaviour
{
    public Megafono Mega;
    public Colliderinventario collision;
    
    // Start is called before the first frame update
    void Start()
    {
        collision = FindObjectOfType<Colliderinventario>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ScriptHold()
    {
        Mega = collision.Mega;
    }
}
