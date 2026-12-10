using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button5 : MonoBehaviour
{
    private bool placelock;
    private bool existlock = false;
    public static bool exist = false;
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
                if(Mathf.Round(Player.PlaYer) == Mathf.Round(Button5.location))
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
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
                }
            }
            else
            {
                exist = false;
                existlock = false;
                OPENUP = false;
                placelock = false;
            }
        }
        else
        {
            exist = false;
            existlock = false;
            OPENUP = false;
            placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
}
