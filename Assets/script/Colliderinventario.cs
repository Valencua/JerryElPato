using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Colliderinventario : MonoBehaviour
{
    public Inventario inv;
    public bool inrange;
    public GameObject trigger;
    public GameObject Item;
    public ItemHolder Hold;
    public GameObject Megafono;


    private void Start()
    {
        Hold = FindObjectOfType<ItemHolder>();
        inv = FindObjectOfType<Inventario>();
        Megafono = GameObject.Find("megafonocopy");
    }

    private void OnTriggerEnter2D(Collider2D coll)
    {
        Debug.Log(coll);

        if (coll.CompareTag("Item"))
        {
            inrange = true;
            trigger = coll.gameObject;
            switch (trigger.name)
            {
                case "megafono":
                    Item = GameObject.Find("megafonocopy");
                    break;

                case "Hoja con jarabee":
                    Item = GameObject.Find("Hojaconjarabecopy");
                    break;
            }
        }
    }

        
            

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && inrange)
        {
            inv.AddItem(trigger);
            Hold.ScriptHold();
            Destroy(trigger);
            
        }
    }

    private void OnTriggerExit2D (Collider2D coll)
    {
        inrange = false; 
    }

    //public void AddItem(GameObject item)
    //{
    //    Debug.Log(Bag.Count);
    //    for (int i = 0; i < Bag.Count; i++)
    //    {
    //        Debug.Log(Bag[i]);
    //        if (Bag[i].GetComponent<Image>().enabled == false)
    //        {
    //            Bag[i].GetComponent<Image>().enabled = true;
    //            Bag[i].GetComponent<Image>().sprite = item.GetComponent<SpriteRenderer>().sprite;
    //            break;
    //        }
    //    }
    //}
}

