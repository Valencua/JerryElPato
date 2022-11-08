using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BattleHUD : MonoBehaviour
{
    public Text nameText;
    public Text lvlText;
    public Slider HPslider;
    public Slider VocalCordsSlider;


    public void SetPlayerHUD(PlayerUnit unit)
    {
        nameText.text = unit.unitName;
        lvlText.text = "Lvl" + unit.unitLevel;
        HPslider.maxValue = unit.MaxHP;
        HPslider.value = unit.CurrentHP;
        VocalCordsSlider.maxValue = unit.MaxVocalCords;
        VocalCordsSlider.value = unit.CurrentVocalCords;

    }

    public void SetEnemyHUD(EnemyUnit unit)
    {
        nameText.text = unit.unitName;
        lvlText.text = "Lvl" + unit.unitLevel;
        HPslider.maxValue = unit.MaxHP;
        HPslider.value = unit.CurrentHP;
        VocalCordsSlider.maxValue = unit.MaxVocalCords;
        VocalCordsSlider.value = unit.CurrentVocalCords;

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
