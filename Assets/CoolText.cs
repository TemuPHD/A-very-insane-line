using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoolText : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.crankitup == true)
        {
            if(Crank.rotateat >= Crank.rotateatgoal - 8)
            {
                if(Crank.rotateat >= Crank.rotateatgoal - 5)
                {
                    if(Crank.rotateat >= Crank.rotateatgoal - 2)
                    {
                        if(Player.Eleven == true)
                        {
                            GetComponent<TextMeshPro>().text = "      11  11  11"; 
                        }
                        else
                        GetComponent<TextMeshPro>().text = "CRANK IT UP"; 
                    }
                    else{
                        if(Player.Eleven == true)
                        {
                            GetComponent<TextMeshPro>().text = "    11  11"; 
                        }
                        else
                    GetComponent<TextMeshPro>().text = "CRANK IT"; 
                    }
                }
                else{
                    if(Player.Eleven == true)
                    {
                        GetComponent<TextMeshPro>().text = "  11"; 
                    }
                    else
                GetComponent<TextMeshPro>().text = "CRANK"; 
                }
            }
            else
            {
                GetComponent<TextMeshPro>().text = ""; 
            }
        }
    }
}
