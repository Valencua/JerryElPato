using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LastLocation : MonoBehaviour
{
    public static Vector3 lastPosition;
    public static LastLocation instance;


    // Start is called before the first frame update
    void Start()
    {
     
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (instance = null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance.gameObject);
        }

    }

    // Update is called once per frame
    public void Locate()
    {
        lastPosition = GameObject.Find("Jerry").transform.position;
    }
}
