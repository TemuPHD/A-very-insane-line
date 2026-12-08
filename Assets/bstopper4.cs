using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bstopper4 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.lavatiles == false)
        {
            gameObject.transform.position = new Vector3(-139.35f,Burntileplace7.location,-99.33f);
        }
        else{
        if(Burnprime4.BURN == false)
        {
           gameObject.transform.position = new Vector3(139.35f,Burntileplace4.location,13.33f);
            StartCoroutine(WaitForFunction(0.1f)); 
        }
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    gameObject.transform.position = new Vector3(-139.35f,Burntileplace4.location,-99.33f);
    }
}
