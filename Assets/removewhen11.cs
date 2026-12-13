using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class removewhen11 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Eleven == true)
        {
            GetComponent<TextMeshPro>().text = "";
        }
        else
        {
            GetComponent<TextMeshPro>().text = "Lava Rising";
        }
    }
}
