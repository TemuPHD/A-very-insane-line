using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Alpyhuspecialattack : MonoBehaviour
{
    private bool Startlock = false;
    public static float distancedown;
    public static float orangeattack;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        distancedown = gameObject.transform.position.y;
        if(Player.YourHOTnow == true)
        {
            if (Player.crankitup == false)
            {
                if(Startlock == false)
                {
                    if(MYspecialattack.broadcast == true){
                    gameObject.transform.position = new Vector3(139.24f,25.8f,13.33f);
                    Startlock = true;
                    }
                }
                else
                {
                    if(Player.ismoving == true)
                    {
                       gameObject.transform.position = new Vector3(139.24f,distancedown-0.05f,13.33f); 
                    }
                    else
                    gameObject.transform.position = new Vector3(139.24f,distancedown-0.1f,13.33f);
                    if(distancedown <= -50.51)
                    {
                        gameObject.transform.position = new Vector3(139.24f,25.8f,13.33f);
                    }
                }

            }
            else
            {
                orangeattack = 0;
                Startlock = false;
                gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            }
        }
        else
        {
            orangeattack = 0;
            Startlock = false;
            gameObject.transform.position = new Vector3(999.37f,-999.85f,99.47f);
        }
        if(Player.ismoving == false)
        {
            if(Mathf.Round(Player.PlaYer) == Mathf.Round(Alpyhuspecialattack.distancedown))
            {
                orangeattack = orangeattack+0.075f;
            }
        }
    }
}
