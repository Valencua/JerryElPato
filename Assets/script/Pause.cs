using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject pausa;
    private bool SeVe;
    // Start is called before the first frame update
    void Start()
    {
        SeVe = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Cancel"))
        {
            SeVe = !SeVe;
        }
        if (SeVe)
        {
            pausa.SetActive(true);
        }
        else
        {
            pausa.SetActive(false);
        }
    }
}
