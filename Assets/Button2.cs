using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button2 : MonoBehaviour
{
    private bool placelock;
    public static bool OPENUP = false;
    public static float location;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.buttongates == true)
        {
            if(Player.crankitup == false)
            {
                if(placelock == false)
                {
                    location = Random.Range(-34,28);
                    placelock = true;
                }
                gameObject.transform.position = new Vector3(139.35f,location,13.33f);
                if(Mathf.Round(Player.PlaYer) == Mathf.Round(Button2.location))
                {
                    if (Input.GetKeyDown(KeyCode.Space))
        {
                    OPENUP = true;}
                }
                if(Mathf.Floor(Player.PlaYer) == Mathf.Round(location))
                {
                    if (Input.GetKeyDown(KeyCode.Space))
        {
                    OPENUP = true;}
                }
            }
            else
            {
                OPENUP = false;
                placelock = false;
            }
        }
        else
        {
            OPENUP = false;
            placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
}
