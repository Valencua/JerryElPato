using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InstantiateInv : MonoBehaviour
{
    public GameObject invPrefab;
    // Start is called before the first frame update
    void Start()
    {
        Instantiate(invPrefab);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
