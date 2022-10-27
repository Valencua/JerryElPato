using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventario : MonoBehaviour
{
    public List<GameObject> Bag = new List<GameObject>();
    public GameObject inv;
    public GameObject Selector;
    public int ID;
    public IsVisible InvVisible;




    public void Navegar()
    
    {
        if (InvVisible.Visible == true)
        { 
        if (Input.GetKeyDown(KeyCode.C) && ID<Bag.Count - 1)
        {

            ID++;

        }
        if (Input.GetKeyDown(KeyCode.Z) && ID > 0)
        {

            ID--;

        }
        }
        if (Selector)
            Selector.transform.position = Bag[ID].transform.position;
        
    }

    void Update()
    {
        Navegar();
    }

   



    //// Start is called before the first frame update
    //void Awake()
    //{
    //    inv = Instantiate(invPreFab);

    //}

    public void AddItem(GameObject item)
    {
        Debug.Log(Bag.Count);
        for (int i = 0; i < Bag.Count; i++)
        {
            Debug.Log(Bag[i]);
            if (Bag[i].GetComponent<Image>().enabled == false)
            {
                Bag[i].GetComponent<Image>().enabled = true;
                Bag[i].GetComponent<Image>().sprite = item.GetComponent<SpriteRenderer>().sprite;
                break;
            }
        }
    }
}
