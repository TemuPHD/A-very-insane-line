using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stunted : MonoBehaviour
{
    AudioSource myAudioSource;
    private bool stunted = false;
    private bool audiolock = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(Gate.Stun == true)
        {
            stunted = true;
        }
        if(Swapgate.Stun == true)
        {
            stunted = true;
        }
        if(Swapgate2.Stun == true)
        {
            stunted = true;
        }
        if(SwapgateBside.Stun == true)
        {
            stunted = true;
        }
        if(Gate2.Stun == true)
        {
            stunted = true;
        }
        if(Gate3.Stun == true)
        {
            stunted = true;
        }
        if(Gate4.Stun == true)
        {
            stunted = true;
        }
        if(Gate5.Stun == true)
        {
            stunted = true;
        }
        if(Gate6.Stun == true)
        {
            stunted = true;
        }
        if(Gate7.Stun == true)
        {
            stunted = true;
        } 
        if(Gate.Stun == false)
        {
            if(Swapgate.Stun == false)
        {
            if(Swapgate2.Stun == false)
        {
            if(SwapgateBside.Stun == false)
        {
            if(Gate2.Stun == false)
        {
            if(Gate3.Stun == false)
        {
            if(Gate4.Stun == false)
        {
            if(Gate5.Stun == false)
        {
            if(Gate6.Stun == false)
        {
            if(Gate7.Stun == false)
        {
            stunted = false;
        } 
        }
        }
        }
        }
        }
        }
        }
        }
        }
        if(stunted == true)
        {
            gameObject.transform.position = new Vector3(139.37f,Player.PlaYer,12.47f);
            if(audiolock == false)
            {
                myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();
            audiolock = true;
            }
        }
        else
        {
            audiolock = false;
            gameObject.transform.position = new Vector3(-77,-777,-77);
        }
        myAudioSource = GetComponent<AudioSource>();
        myAudioSource.volume = 1;
    }
}
