using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pathfall : MonoBehaviour
{
    public static float fallen = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        fallen = gameObject.transform.position.y;
        if (Player.Eleven == true)
        {
            gameObject.transform.position = new Vector3(386.1f,gameObject.transform.position.y-0.5f,13.4f);
            transform.Rotate(0,0,30f * Time.deltaTime);
        }
        else
        {
            gameObject.transform.position = new Vector3(386.1f,2.87f,13.4f);
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
        }
    }
}
