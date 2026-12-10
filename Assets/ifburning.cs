using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ifburning : MonoBehaviour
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
            if(Player.lavatiles == true)
            {
                GetComponent<TextMeshPro>().text = "Burning tiles";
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
