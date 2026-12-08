using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Myspecialwarn2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(MyOTHERspecialattack.distancedown <= -36.51)
        {
            if(MyOTHERspecialattack.distancedown > -99)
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
