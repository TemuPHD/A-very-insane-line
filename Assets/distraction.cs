using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class distraction : MonoBehaviour
{
    public static float disdown = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        disdown = gameObject.transform.position.y;
        if(Player.Eleven == false)
        {
            gameObject.transform.position = new Vector3(139.3f,45.39f,12.78f);
        }
        else
        {
            gameObject.transform.position = new Vector3(139.3f,gameObject.transform.position.y-0.5f,12.78f);
            if(distraction.disdown <= -50)
            gameObject.transform.position = new Vector3(139.3f,45.39f,12.78f);
        }
    }
}
