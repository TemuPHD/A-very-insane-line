using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lavarise3 : MonoBehaviour
{
    private bool placelock;
    public static float location;
    public static float heatitup = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.burninghigher == true)
        {
            if(Player.crankitup == false)
            {
                if(placelock == false)
                {
                    location = Random.Range(-34,28);
                    placelock = true;
                }
                gameObject.transform.position = new Vector3(139.35f,location,13.33f);
                if(Mathf.Round(Player.PlaYer) == Mathf.Round(Lavarise3.location))
                {
                    if (Input.GetKeyDown(KeyCode.Space))
                    {
                        Lavarise.heatitup = Lavarise.heatitup+0.01f;
                    }
                }
                if(Mathf.Round(Button.location) == Mathf.Round(location))
                {
                    location = Random.Range(-34,28);
                }
                if(Mathf.Round(Button2.location) == Mathf.Round(location))
                {
                    location = Random.Range(-34,28);
                }
                if(Mathf.Round(Button3.location) == Mathf.Round(location))
                {
                    location = Random.Range(-34,28);
                }
                if(Mathf.Round(Button4.location) == Mathf.Round(location))
                {
                    location = Random.Range(-34,28);
                }
                if(Mathf.Round(Button5.location) == Mathf.Round(location))
                {
                    location = Random.Range(-34,28);
                }
                if(Mathf.Round(Button6.location) == Mathf.Round(location))
                {
                    location = Random.Range(-34,28);
                }
                if(Mathf.Round(Button7.location) == Mathf.Round(location))
                {
                    location = Random.Range(-34,28);
                }
            }
            else
            {
                heatitup = 0;
                placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            }
            
        }
        else
        {
            heatitup = 0;
            placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
}
