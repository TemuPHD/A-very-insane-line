using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Bane01explain : MonoBehaviour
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
            GetComponent<TextMeshPro>().text = "Lethal Lava Rises";
        }
        else
        {
            if(Player.ban1 == true)
            {
                GetComponent<TextMeshPro>().text = "";
            }
            else{
            if(Player.choice1 == 0)
            {
                GetComponent<TextMeshPro>().text = "Burning tiles: Adds tiles that become orange before turning deadly";
            }
            if(Player.choice1 == 1)
                {
                    GetComponent<TextMeshPro>().text = "Slick Tiles: Adds tiles that you CAN'T stop on (Note things like buttons that are triggered with space [aka buttons] will still work, just no stopping)";
                }
                if(Player.choice1 == 2)
                {
                    GetComponent<TextMeshPro>().text = "Boost tiles: Increases your speed upon entry and the speed boost will be kept until the next time you stop";
                }
                if(Player.choice1 == 3)
                {
                    GetComponent<TextMeshPro>().text = "";
                }
            }
        }
    }
}
