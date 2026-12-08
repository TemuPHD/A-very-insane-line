using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Bane02explain : MonoBehaviour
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
            if(Player.ban2 == true)
            {
                GetComponent<TextMeshPro>().text = "";
            }
            else{
            if(Player.choice2 == 0)
            {
                GetComponent<TextMeshPro>().text = "Button Gates: Adds gates that stun you for 2 seconds if you don't stop on the button before them";
            }
            if(Player.choice2 == 1)
                {
                    GetComponent<TextMeshPro>().text = "Lava Heater: Adds yellow buttons that increase lava rate if stopped on";
                }
                if(Player.choice2 == 2)
                {
                    GetComponent<TextMeshPro>().text = "Swap Gates: Adds gates that toggle on and off whenever you press W (you don't have to be stopped). Crashing into one stuns you for 1 second";
                }
                if(Player.choice2 == 3)
                {
                    GetComponent<TextMeshPro>().text = "";
                }
            }
        }
    }
}
