using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventario : MonoBehaviour
{
    public List<GameObject> Bag = new List<GameObject>();
    public GameObject inv;
    //public bool isVisible;
    public GameObject Selector;
    public int ID;

    public void Navegar()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow) && ID<Bag.Count - 1)
        {

            ID++;

        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) && ID > 0)
        {

            ID--;

        }
        if(Selector)
            Selector.transform.position = Bag[ID].transform.position;
    }

    // Update is called once per frame
    //void Update()
    //{
    //    gameObject.SetActive(isVisible);
    //    if (Input.GetKeyDown(KeyCode.E))
    //    {
    //        isVisible = !isVisible;
    //    }
    //    Navegar();
    //}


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
