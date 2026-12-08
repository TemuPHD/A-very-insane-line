using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jarvisactivatespeedgear3 : MonoBehaviour
{
    private bool placelock;
    public static bool SPEEDTIME;
    public static float location;
    private bool existlock = false;
    public static bool exist = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.riskreward == true)
        {
            if(Player.crankitup == false)
            {
                if(existlock == false)
                {
                    if(Random.Range(1,4) == 3)
                    exist = true;
                    existlock = true;
                }
                if(exist == true){
                if(placelock == false)
                {
                    location = Random.Range(-34,28);
                    placelock = true;
                }
                gameObject.transform.position = new Vector3(139.35f,location,13.33f);
                if(Mathf.Round(Player.PlaYer) == Mathf.Round(location))
                {
                    if(Player.ismoving == true)
                    {
                        SPEEDTIME = true;
                    }
                    else
                    {
                        SPEEDTIME = false;
                    }
                }
                else
                {
                    SPEEDTIME = false;
                }
                }
                else
                {
                    SPEEDTIME = false;
                    placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
                }
                
            }
            else
            {
                exist = false;
                existlock = false;
                SPEEDTIME = false;
                placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            }
        }
        else
        {
            exist = false;
                existlock = false;
            SPEEDTIME = false;
            placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
}
