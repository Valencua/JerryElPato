using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool[] destruir = new bool[8];

    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        for (int i = 0; i < destruir.Length; i++)
        {
            destruir[i] = true;
        }
    }

}
