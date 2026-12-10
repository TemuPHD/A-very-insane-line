using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flickerbar : MonoBehaviour
{
    public static bool primed = false;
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
     if(Player.Flickerbar == true)
        {
            if(Player.crankitup == false)
            {
                if(Startlock == false)
                {
                    gameObject.transform.position = new Vector3(139.24f,25.8f,13.33f);
                    Startlock = true;
                }
                        if(primed == true)
                    {
                       gameObject.transform.position = new Vector3(139.24f,distancedown-0.00625f,-9913.33f);  
                    }
                    else{
                        if(FlickerbarPrime.ignited == true)
                        {
                           gameObject.transform.position = new Vector3(139.24f,distancedown-0.00625f,-9913.33f);   
                        }
                        else
                       gameObject.transform.position = new Vector3(139.24f,distancedown-0.00625f,13.33f); 
                    }
                    if(distancedown <= -44.51)
                    {
                        gameObject.transform.position = new Vector3(139.24f,25.8f,13.33f);
                    }
                    if(primed == false)
                {
                    if(FlickerbarPrime.ignited == false)
                    StartCoroutine(WaitForFunction(2f));
                }
            }
            else
            {
                FlickerbarPrime.ignited = false;
                primed = false;
                Startlock = false;
                gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            }
        }
        else
        {
            primed = false;
            FlickerbarPrime.ignited = false;
            Startlock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    primed = true;
}
}
