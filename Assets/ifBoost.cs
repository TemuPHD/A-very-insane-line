using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class ifBoost : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Eleven == false)
        {
            if(Player.riskreward == true)
            {
                GetComponent<TextMeshPro>().text = "Boost tiles";
            }
            else
            {
                GetComponent<TextMeshPro>().text = "";
            }
        }
        else
        {
            GetComponent<TextMeshPro>().text = "";
        }
    }
}
