using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Visiontrack : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Audioset == false){
        if(Deathrise.Charred == true)
        {
            gameObject.transform.position = new Vector3(525.37f,1.8f,-16.2f);
        }
        else{
        if(Player.Online == true)
        {
            if(Player.crankitup == true)
            {
     if(Crank.choicetime == true)
        {
            gameObject.transform.position = new Vector3(384.3f,1.8f,-22.7f);
        }
        else
                gameObject.transform.position = new Vector3(267.4f,1.8f,-17.3f);
            }
                    else
                    {
                        if(Deathrise.lavarise >= -68.2)
                        {
                            gameObject.transform.position = new Vector3(141.3f,(Deathrise.lavarise+68.2f)*0.33f-6.3f,(Deathrise.lavarise+68.2f)*0.6f-47);
                        }
                        else
            gameObject.transform.position = new Vector3(141.3f,-6.3f,-47);
                    }
        }
        else
        {
            gameObject.transform.position = new Vector3(0f,1f,-10);
        }
        }
        }
        else
        {
            gameObject.transform.position = new Vector3(-125.5f,3.3f,1.7f);
        }
    }
}
