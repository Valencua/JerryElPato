using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemHolder : MonoBehaviour
{
    public GameObject Item1;
    public GameObject Item2;
    public GameObject Item3;
    public GameObject Item4;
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
        if (Item1 == false)
        {
            Item1 = collision.Item;
        }
        else if (Item2 == false && Item1 == true)
        {
            Item2 = collision.Item;
        }
        else if (Item3 == false && Item2 == true)
        {
            Item3 = collision.Item;
        }
        else if (Item4 == false && Item3 == true)
        {
            Item4 == collision.Item;
        }
    }
}
