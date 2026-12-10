using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bane3 : MonoBehaviour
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
            gameObject.transform.position = new Vector3(386.1f,8,913.33f);
        }
        else
        {
            if(Player.choice3 == 3)
            {
                gameObject.transform.position = new Vector3(-386.1f,13,-913.33f);
            }
            else{
            if(Player.ban3 == false){
                gameObject.transform.position = new Vector3(386.1f,2,13.33f);
            }
            else
            {
                gameObject.transform.position = new Vector3(-386.1f,13,-913.33f);
            }
            }
            
        }
    }
}
