using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Tip : MonoBehaviour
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
            GetComponent<TextMeshPro>().text = "Stop on an option to select it"; 
        }
        else
        {
            GetComponent<TextMeshPro>().text = "";
        }
    }
}
