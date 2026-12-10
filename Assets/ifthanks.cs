using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class ifthanks : MonoBehaviour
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
            GetComponent<TextMeshPro>().text = "Thank you for Playing, you're the best!";
        }
        else
        {
            GetComponent<TextMeshPro>().text = "";
        }
    }
}
