using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swapgate : MonoBehaviour
{
    private bool placelock;
    public static float location;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.swapstoleagain == true)
        {
            if(Player.crankitup == false)
            {
                if(placelock == false)
                {
                    location = Random.Range(-34,28);
                    placelock = true;
                }
                if(Player.SwapsideB == true)
                {
                    gameObject.transform.position = new Vector3(139.35f,location,13.33f);
                }
                else
                {
                    gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f); 
                }
            }
            else
            {
               placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f); 
            }
        }
        else
        {
            placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
}
