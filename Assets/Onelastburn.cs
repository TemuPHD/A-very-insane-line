using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Onelastburn : MonoBehaviour
{
    AudioSource myAudioSource;
    private bool lastlock = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Eleven == true)
        {
           if(lastlock == false)
            {
                if(Player.audio == true){
                myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();
                lastlock = true;
                }
            } 
        }
        else
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();
            lastlock = false;
        }
        myAudioSource = GetComponent<AudioSource>();
        myAudioSource.volume = Player.volume;
        if(Deathrise.Charred == true)
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();
        }
    }
}
