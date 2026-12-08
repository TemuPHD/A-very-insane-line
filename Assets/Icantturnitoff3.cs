using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Icantturnitoff3 : MonoBehaviour
{
    private bool placelock;
    public static float location;
    public static bool breakless = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.cantstopthis == true)
        {
            if(Player.crankitup == false)
            {
                if(placelock == false)
                {
                    location = Random.Range(-34,28);
                    placelock = true;
                }
                gameObject.transform.position = new Vector3(139.35f,location,13.33f);
                if(Mathf.Round(Player.PlaYer) == Mathf.Round(Icantturnitoff3.location))
                {
                    breakless = true;
                }
                else
                {
                    breakless = false;
                }
                
            }
            else
            {
                breakless = false;
                placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            }
        }
        else
        {
            breakless = false;
            placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
}
