using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hotlandwarn2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Alpyhuspecialattack2.distancedown <= -40.51)
        {
            if(Alpyhuspecialattack2.distancedown > -99)
            gameObject.transform.position = new Vector3(139.24f,25.8f,13.33f);
            else
            {
                gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
}
