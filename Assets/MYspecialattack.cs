using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MYspecialattack : MonoBehaviour
{
    private bool Startlock = false;
    private bool braodcastlock = false;
    public static bool broadcast = false;
    public static float distancedown;
    public static float blueheatrise = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        distancedown = gameObject.transform.position.y;
        if(Player.YourBluenow == true)
        {
            if (Player.crankitup == false)
            {
                if(Startlock == false)
                {
                    gameObject.transform.position = new Vector3(139.24f,25.8f,13.33f);
                    Startlock = true;
                }
                else
                {
                    if(Player.ismoving == true)
                    {
                       gameObject.transform.position = new Vector3(139.24f,distancedown-0.05f,13.33f); 
                    }
                    else
                    gameObject.transform.position = new Vector3(139.24f,distancedown-0.1f,13.33f);
                    if(distancedown <= -5.7)
                    {


                            MYspecialattack.broadcast = true;

                    }
                    if(distancedown <= -46.51)
                    {
                        gameObject.transform.position = new Vector3(139.24f,25.8f,13.33f);
                    }
                }

            }
            else
            {
                blueheatrise = 0;
                MYspecialattack.broadcast = false;
                braodcastlock = false;
                Startlock = false;
                gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            }
        }
        else
        {
            blueheatrise = 0;
            MYspecialattack.broadcast = false;
            Startlock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
        if(Player.ismoving == true)
        {
            if(Mathf.Round(Player.PlaYer) == Mathf.Round(MYspecialattack.distancedown))
            {
                blueheatrise = blueheatrise+0.075f;
            }
        }
    }
}
