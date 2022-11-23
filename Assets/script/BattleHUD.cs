using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class BattleHUD : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public Slider HPslider;
    public Slider VocalCordsSlider;


    public void SetHUD(Unit unit)
    {
        nameText.text = unit.unitName;
        HPslider.maxValue = unit.MaxHP;
        HPslider.value = unit.CurrentHP;
        VocalCordsSlider.maxValue = unit.MaxVC;
        VocalCordsSlider.value = unit.CurrentVC;

    }

    public void SetHP(int hp)
    {
        HPslider.value = hp;
    }

    public void SetVC(int vc)
    {
        VocalCordsSlider.value = vc;
    }
    
}
