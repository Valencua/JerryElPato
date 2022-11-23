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
    public BattleSystem Battle;
    public Image Slot1;
    public Image Slot2;
    public Image Slot3;
    public Image Slot4;
    public GameObject Item1;
    public GameObject Item2;
    public GameObject Item3;
    public GameObject Item4;
    public ItemHolder hold;
    public Colliderinventario collision;
    bool canInteract = false;
    public static Inventario instance;


    public void Start()
    {
        //Battle = FindObjectOfType<BattleSystem>(); 
    }
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance.gameObject);
        }
    }

    public void Navegar()

    { 
            if (InvVisible.Visible == true)
            {
                if (Input.GetKeyDown(KeyCode.C) && ID < Bag.Count - 1)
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

    public void NavegarCombate()
    {
        if (Battle.state == BattleState.PLAYERTURN)
        {



            if (InvVisible.Visible == true)
            {
                if (Input.GetKeyDown(KeyCode.C) && ID < Bag.Count - 1)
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
            
            canInteract = true;
                 
          
        }


    }

   


    void Update()
    {
        Battle = FindObjectOfType<BattleSystem>();
        Navegar();
        if(canInteract)
        {
            if (Input.GetKeyDown(KeyCode.E) && ID == 0)
            {
                
                canInteract = false;
                if (Slot1 == true)
                {

                    if (Item1 == GameObject.Find("megafonocopy"))
                    {
                        Debug.Log("uso megafono");
                        Megafono Megascript = Item1.GetComponent<Megafono>();
                        StartCoroutine(Megascript.MegafonoBattle());

                    }
                    else if (Item1 == GameObject.Find("Hojaconjarabecopy"))
                    {
                        HojaConJarabe Hojascript = Item1.GetComponent<HojaConJarabe>();
                        StartCoroutine(Hojascript.HojaConJarabeCura());
                    }
                }


            }
            else if (Input.GetKeyDown(KeyCode.X))
            {
                InvVisible.inv.gameObject.SetActive(false);
                InvVisible.Visible = false;
                Battle.PlayerTurn();
            }
        }
    }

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

    public void InvCombate()
    {
        hold = FindObjectOfType<ItemHolder>();
        Item1 = hold.Item1;
        Item2 = hold.Item2;
        Item3 = hold.Item3;
        Item4 = hold.Item4;

        NavegarCombate();
    }
}


