using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverrST : MonoBehaviour
{
    private bool musiclock;
    AudioSource myAudioSource;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Deathrise.Charred == false)
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();
            musiclock = false;
        }
        else
        {
            if(musiclock == false){
                if(Player.audio == true){
                    if(Player.Eleven == false){
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();
            musiclock = true;
                    }
                }
            }
        }
        myAudioSource = GetComponent<AudioSource>();
        myAudioSource.volume = Player.volume;
    }
}
