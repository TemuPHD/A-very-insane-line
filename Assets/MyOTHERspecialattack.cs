using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyOTHERspecialattack : MonoBehaviour
{
    private bool Startlock = false;
    public static float distancedown;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        distancedown = gameObject.transform.position.y;
        if(MYspecialattack.broadcast == true)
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
                       gameObject.transform.position = new Vector3(139.24f,distancedown-0.025f,13.33f); 
                    }
                    else
                    gameObject.transform.position = new Vector3(139.24f,distancedown-0.05f,13.33f);
            }

            if(distancedown <= -49.51)
                    {
                        gameObject.transform.position = new Vector3(139.24f,25.8f,13.33f);
                    }
        }
        else
        {
            Startlock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
        if(Player.ismoving == true)
        {
            if(Mathf.Round(Player.PlaYer) == Mathf.Round(MyOTHERspecialattack.distancedown))
            {
                MYspecialattack.blueheatrise = MYspecialattack.blueheatrise+0.075f;
            }
        }
    }
}
