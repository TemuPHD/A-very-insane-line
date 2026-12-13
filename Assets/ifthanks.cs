using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class ifthanks : MonoBehaviour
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
        if(Player.Eleven == true)
        {
            GetComponent<TextMeshPro>().text = "Thank you for Playing, you're the best!";
            if(musiclock == false)
            {
                if(Deathrise.Charred == true){
                myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();
            musiclock = true;
                }
            }
        }
        else
        {
            GetComponent<TextMeshPro>().text = "";
            musiclock = false;
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();
        }
    }
}
