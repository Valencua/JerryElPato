using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Colliderinventario : MonoBehaviour
{
    public Inventario inv;
    public bool inrange;
    public GameObject trigger;
    public GameObject Mega;
    public ItemHolder Hold;

    private void Start()
    {
        Hold = FindObjectOfType<ItemHolder>();
        inv = FindObjectOfType<Inventario>();
    }
    private void OnTriggerEnter2D(Collider2D coll)
    {
        Debug.Log(coll);

        if (coll.CompareTag("Item"))
        {
            inrange = true;
            trigger = coll.gameObject;
            if (trigger.GetComponent<Megafono>() == true)
            {
                Mega = trigger;
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && inrange)
        {
            inv.AddItem(trigger);
            Destroy(trigger);
            Hold.ScriptHold();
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

