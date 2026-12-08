using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crank : MonoBehaviour
{
    private bool goallock = false;
    public static bool choicetime = false;
    public static float rotateat = 0;
    public static float rotateatgoal = 0;
    // Start is called before the first frame update
    void Start()
    {
        transform.eulerAngles = new Vector3(0f, 0f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        Crank.rotateat = transform.localEulerAngles.z;
        if(Player.crankitup == true)
        {
            if(goallock == false)
            {
             Crank.rotateatgoal = Crank.rotateat+10;   
             goallock = true;
            }
            if((Crank.rotateatgoal) >= (Crank.rotateat))
            {
                transform.Rotate(0,0,3f * Time.deltaTime);
            }
            else
            {
                choicetime = true;
            }
        }
        else
        {
            goallock = false;
            choicetime = false;
        }
        if(Deathrise.Charred == true)
        {
            goallock = false;
            choicetime = false;
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
        }
    }
}
