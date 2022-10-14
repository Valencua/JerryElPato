using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControler : MonoBehaviour
{
    private GameObject target;

    

    private float posX;
    private float posY;

    public float derechaMax;
    public float izquierdaMax;

    public float alturaMax;
    public float alturaMin;

    public float speed;
    public bool encendida = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Move_Cam()
    {
        if (encendida)
            {
                if (target)
                {
                    posX = target.transform.position.x;
                    posY = target.transform.position.y;
                    float X = Mathf.Clamp(posX, izquierdaMax, derechaMax);
                    float Y = Mathf.Clamp(posY, alturaMin, alturaMax);
                    transform.position = Vector3.Lerp(transform.position, new Vector3(X, Y, -1), speed * Time.deltaTime);
                }
            }
    }

    // Update is called once per frame
    void Update()
    {
        if(target == null)
        {
            target = GameObject.FindGameObjectWithTag("Jerry");
            posX = target.transform.position.x;
            posY = target.transform.position.y;
            float X = Mathf.Clamp(posX, izquierdaMax, derechaMax);
            float Y = Mathf.Clamp(posY, alturaMin, alturaMax);
            transform.position = new Vector3(X, Y, -1);
        }
        Move_Cam();
    }
}
