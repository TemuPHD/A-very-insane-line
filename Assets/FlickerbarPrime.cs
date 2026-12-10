using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlickerbarPrime : MonoBehaviour
{
    public static bool ignited;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Flickerbar.primed == true)
        {
            gameObject.transform.position = new Vector3(139.24f,Flickerbar.distancedown-0.0125f,13.33f); 
            if(Flickerbar.primed == true){
            if(ignited == false)
            {
                StartCoroutine(WaitForFunction(0.5f));
            }
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    ignited = true;
    Flickerbar.primed = false;
}
}
