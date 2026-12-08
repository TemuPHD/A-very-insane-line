using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Burnprime5 : MonoBehaviour
{
    public static bool BURN = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Burntileplace5.primed == true)
        {
            gameObject.transform.position = new Vector3(139.35f,Burntileplace5.location,13.33f);
            StartCoroutine(WaitForFunction(0.5f));
        }
        else
        {
            gameObject.transform.position = new Vector3(139.35f,Burntileplace5.location,-99.33f);
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    BURN = true;
    Burntileplace5.primed = false;
}
}
