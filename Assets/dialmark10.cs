using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dialmark10 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.Eleven == false)
        {
            if(Crank.rotateat >= 95)
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,0);
            else
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-99);
        }
        else
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-99);
        }
    }
}
