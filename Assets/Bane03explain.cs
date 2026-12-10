using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Bane03explain : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Ascents == 1)
        {
            GetComponent<TextMeshPro>().text = "";
        }
        else
        {
            if(Player.ban3 == true)
            {
                GetComponent<TextMeshPro>().text = "";
            }
            else{
            if(Player.choice3 == 0)
            {
                GetComponent<TextMeshPro>().text = "Papyrus Special: Adds Blue bars that decend and are Lethal if you are moving when they touch you";
            }
            if(Player.choice3 == 1)
                {
                    GetComponent<TextMeshPro>().text = "Hotlands Special: Adds Orange bars that decend and are Lethal if you are NOT moving when they touch you";
                }
                if(Player.choice3 == 2)
                {
                    GetComponent<TextMeshPro>().text = "Flicker Bar: Adds a bar that decends. It will turn orange before becoming lethal";
                }
                if(Player.choice3 == 3)
                {
                 GetComponent<TextMeshPro>().text = "";   
                }
            }
        }
    }
}
