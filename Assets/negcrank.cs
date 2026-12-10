using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class negcrank : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Eleven == true)
        {
            transform.Rotate(0,0,190f * Time.deltaTime);
        }
        else
        transform.eulerAngles = new Vector3(0f, 0f, Crank.rotateat*-1);
    }
}
