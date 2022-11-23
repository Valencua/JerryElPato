using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class halcón : MonoBehaviour
{
    public Animator player;
    public PlayerControler playermove;
    public Halcóndiag diálogo;
    public Animator halcon;
    public GameObject canvas;
    public bool dentro;
    // Start is called before the first frame update
    void Start()
    {
        diálogo.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jerry"))
        {
            canvas.SetActive(true);
            dentro = true;
            player.enabled = false;
            diálogo.enabled = true;
            halcon.SetTrigger("viendo");
        }
        
    }
}
