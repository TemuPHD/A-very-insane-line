using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Micheck : MonoBehaviour
{
    AudioSource myAudioSource;
    private bool testlock;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Audioset == true)
        {
            if(testlock == false)
            {
                myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();
                testlock = true;
            }
        }
        else
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();
            testlock = false;
        }
        myAudioSource = GetComponent<AudioSource>();
        myAudioSource.volume = Player.volume;
    }
}
