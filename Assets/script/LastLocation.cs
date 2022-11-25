using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LastLocation : MonoBehaviour
{
    public static Vector3 lastPosition;


    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    public void Locate()
    {
        lastPosition = GameObject.Find("Jerry").transform.position;
    }
}
