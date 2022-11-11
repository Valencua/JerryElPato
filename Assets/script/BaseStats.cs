using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseStats : MonoBehaviour
{
    public int HP;
    public int VC;
    public int XP;
    public int DMG;
    public int LV;
    public PlayerUnit Unit;
    public GameObject Jerry;



    public void Start()
    {
        DontDestroyOnLoad(this.gameObject);

        Jerry = GameObject.Find("Jerry");
        Unit = Jerry.GetComponent<PlayerUnit>();

        PlayerPrefs.SetInt("BaseHP", 100);
        PlayerPrefs.SetInt("BaseVC", 100);
        PlayerPrefs.SetInt("BaseMaxXP", 30);
        PlayerPrefs.SetInt("Damage", 10);
        PlayerPrefs.SetInt("UnitLV", 1);


        SetBase();
    }

    // Update is called once per frame
    public void SetBase()
    {
        HP = PlayerPrefs.GetInt("BaseHP") + Unit.ExtraHP;
        VC = PlayerPrefs.GetInt("BaseVC") + Unit.ExtraVC;
        XP = PlayerPrefs.GetInt("BaseMaxXP") + Unit.ExtraXP;
        DMG = PlayerPrefs.GetInt("Damage") + Unit.ExtraDMG;
        LV = PlayerPrefs.GetInt("UnitLV") + Unit.CurrentLV;
    }
}
