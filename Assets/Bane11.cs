using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bane11 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Eleven == false){
        if(Player.choice1 == 3)
        {
            if(Player.choice2 == 3)
            {
                if(Player.choice3 == 3)
                {
                 gameObject.transform.position = new Vector3(386.1f,5,13.33f);   
                }
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-386.1f,13,-913.33f);
        }
        }
        else
        {
            gameObject.transform.position = new Vector3(-386.1f,13,-913.33f);
        }
    }
}
