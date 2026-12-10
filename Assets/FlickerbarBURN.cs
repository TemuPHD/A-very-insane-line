using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlickerbarBURN : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(FlickerbarPrime.ignited == true)
        {
            gameObject.transform.position = new Vector3(139.24f,Flickerbar.distancedown-0.0125f,13.33f); 
            if(Mathf.Round(Player.PlaYer) == Mathf.Round(Flickerbar.distancedown))
            {
                Deathrise.Charred = true;
            }
            StartCoroutine(WaitForFunction(0.5f));
        }
        else
        {
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    FlickerbarPrime.ignited = false;
}
}
