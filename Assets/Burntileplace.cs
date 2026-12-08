using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Burntileplace : MonoBehaviour
{
    private bool placelock = false;
    private bool primelock = false;
    public static bool primed = false;
    public static float location = 0;
    public static float primetime = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.lavatiles == true)
        {
            if(Player.crankitup == false)
            {
                if(placelock == false)
                {
                    location = Random.Range(-34,28);
                    placelock = true;
                }
                if(primelock == false)
                {
                    primetime = Random.Range(10,21);
                    primelock = true;
                }
                if(primed == false){
                    if(Burningeyes.Reset == false){
                StartCoroutine(WaitForFunction(primetime*0.1f));
                gameObject.transform.position = new Vector3(139.35f,location,13.33f);
                Burningeyes.Reset = true;
                    }
                }
                else
                {
                   gameObject.transform.position = new Vector3(139.35f,location,-99.33f); 
                }
            }
            else
            {
                placelock = false;
                primed = false;
                primelock = false;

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
    primed = true;
}
}
