using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public Slider barrita;
    public float valorbarrita;
    public Image Silenciado;
    // Start is called before the first frame update
    void Start()
    {
        barrita.value = PlayerPrefs.GetFloat("volumen", 0.5f);
        AudioListener.volume = barrita.value;
        Mute(); 
    }

   public void Volumenguardado(float valor)
    {
        valorbarrita = valor;
        PlayerPrefs.SetFloat("volumen", valorbarrita);
        AudioListener.volume = barrita.value;
        Mute();
    }
    public void Mute()
    {
        if (valorbarrita == 0)
        {
            Silenciado.enabled = true;
        }
        else
        {
            Silenciado.enabled = false;
        }
    }
}
