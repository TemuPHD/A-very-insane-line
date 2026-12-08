using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Burntileplace7 : MonoBehaviour
{
    private bool placelock = false;
    private bool primelock = false;
    private bool existlock = false;
    private bool exist = false;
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
                if(existlock == false)
                {
                    if(Random.Range(1,4) == 3)
                    exist = true;
                    existlock = true;
                }
                if(exist == true){
                if(placelock == false)
                {
                    location = Random.Range(-34,28);
                    placelock = true;
                }
                if(Burntileplace7.location == Burntileplace.location)
                {
                    location = Random.Range(-34,28);
                }
                if(Burntileplace7.location == Burntileplace2.location2)
                {
                    location = Random.Range(-34,28);
                }
                if(Burntileplace7.location == Burntileplace3.location)
                {
                    location = Random.Range(-34,28);
                }
                if(Burntileplace7.location == Burntileplace4.location)
                {
                    location = Random.Range(-34,28);
                }
                if(Burntileplace7.location == Burntileplace5.location)
                {
                    location = Random.Range(-34,28);
                }
                if(Burntileplace7.location == Burntileplace6.location)
                {
                    location = Random.Range(-34,28);
                }
                if(primelock == false)
                {
                    primetime = Random.Range(10,21);
                    primelock = true;
                }
                if(primed == false){
                    if(Burningeyes7.Reset == false){
                StartCoroutine(WaitForFunction(primetime*0.1f));
                gameObject.transform.position = new Vector3(139.35f,location,13.33f);
                Burningeyes7.Reset = true;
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
                    gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
                }
            }
            else
            {
                placelock = false;
                primed = false;
                existlock = false;
                exist = false;
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
            existlock = false;
            exist = false;
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    primed = true;
}
}
