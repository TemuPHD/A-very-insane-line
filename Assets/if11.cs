using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class if11 : MonoBehaviour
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
            GetComponent<TextMeshPro>().text = "11";
        }
        else
        {
            GetComponent<TextMeshPro>().text = "";
        }
    }
}
