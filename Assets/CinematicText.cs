using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CinematicText : MonoBehaviour
{
    public static bool Shopgone = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Pathfall.fallen <= -1)
        {
            if(Pathfall.fallen <= -16)
            {
                if(Pathfall.fallen <= -31)
                {
                    if(Pathfall.fallen <= -46)
                    {
                        if(Pathfall.fallen <= -61)
                        {
                            if(Pathfall.fallen <= -71)
                            {
                                if(Pathfall.fallen <= -81)
                                {
                                    if(Pathfall.fallen <= -91)
                                    {
                                        if(Pathfall.fallen <= -101)
                                        {
                                            if(Pathfall.fallen <= -111)
                                            {
                                                if(Pathfall.fallen <= -131)
                                                {
                                                    if(Pathfall.fallen <= -161)
                                                    {
                                                        Shopgone = true;
                                                    }
                                                    GetComponent<TextMeshPro>().text = "11"; 
                                                }
                                                else
                                                GetComponent<TextMeshPro>().text = "10"; 
                                            }
                                            else
                                            GetComponent<TextMeshPro>().text = "9"; 
                                        }
                                        else
                                        GetComponent<TextMeshPro>().text = "8"; 
                                    }
                                    else
                                    GetComponent<TextMeshPro>().text = "7"; 
                                }
                                else
                                GetComponent<TextMeshPro>().text = "6"; 
                            }
                            else
                            GetComponent<TextMeshPro>().text = "5"; 
                        }
                        else
                        GetComponent<TextMeshPro>().text = "4"; 
                    }
                    else
                    GetComponent<TextMeshPro>().text = "3"; 
                }
                else
                GetComponent<TextMeshPro>().text = "2"; 
            }
            else
          GetComponent<TextMeshPro>().text = "1";   
        }
        else
        {
            Shopgone = false;
            GetComponent<TextMeshPro>().text = "";
        }
    }
}
