using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Icantturnitoff7 : MonoBehaviour
{
    private bool placelock;
    public static float location;
    public static bool breakless = false;
    private bool existlock = false;
    public static bool exist = false;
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
                if(Mathf.Round(Player.PlaYer) == Mathf.Round(Icantturnitoff7.location))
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
        else
        {
            breakless = false;
            placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
}
