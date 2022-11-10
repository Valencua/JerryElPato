using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playerenabled : MonoBehaviour
{
    public PlayerControler playercontroler;
    // Start is called before the first frame update
    void Start()
    {
        playercontroler.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
