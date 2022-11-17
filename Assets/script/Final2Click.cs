using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Final2Click : MonoBehaviour
{
    public Final2 final2;
    public GameObject final22;
    // Start is called before the first frame update
    void Start()
    {
        final2.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (final2.no)
        {
            final22.SetActive(false);
        }
        if (final2.menu)
        {
            if(Input.GetButtonDown("Submit1"))
            {
                SceneManager.LoadScene(5);
            }
        }
        if (Input.GetButtonDown("Fire1"))
        {
            final2.enabled = true;
        }
    }
}
