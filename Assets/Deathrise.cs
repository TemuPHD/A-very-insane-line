using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Deathrise : MonoBehaviour
{
    AudioSource myAudioSource;
    Rigidbody m_Rigidbody;
    public static bool Charred = false;
    public static float lavarise = 0;
    private bool spamprev = false;
    // Start is called before the first frame update
    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Rigidbody.constraints = 
            RigidbodyConstraints.FreezePosition | 
            RigidbodyConstraints.FreezeRotation;
    }
private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Charred = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        lavarise = gameObject.transform.position.y;
        if(Player.lavatime == true)
        {
            if(Player.crankitup == false)
            {
                if(Player.Eleven == true)
                {
                    if(Player.ismoving == true)
                {
                  gameObject.transform.position = new Vector3(139.2f,gameObject.transform.position.y+0.01f+Lavarise.heatitup+MYspecialattack.blueheatrise+Alpyhuspecialattack.orangeattack+(Player.Ascents-11)*0.015f,13.4f);  
                }
                else
                gameObject.transform.position = new Vector3(139.2f,gameObject.transform.position.y+0.015f+Lavarise.heatitup+MYspecialattack.blueheatrise+Alpyhuspecialattack.orangeattack+(Player.Ascents-11)*0.015f,13.4f);
                }
                else{
                if(Player.ismoving == true)
                {
                  gameObject.transform.position = new Vector3(139.2f,gameObject.transform.position.y+0.01f+Lavarise.heatitup+MYspecialattack.blueheatrise+Alpyhuspecialattack.orangeattack,13.4f);  
                }
                else
                gameObject.transform.position = new Vector3(139.2f,gameObject.transform.position.y+0.015f+Lavarise.heatitup+MYspecialattack.blueheatrise+Alpyhuspecialattack.orangeattack,13.4f);
                }
            }
            else
            {
                gameObject.transform.position = new Vector3(139.2f,-103.9f,13.4f);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(139.2f,-103.9f,13.4f);
        }
        if(Player.Ascents >= 7)
        {
            if(Player.audio == true)
            {
                if(spamprev == false)
                {
              myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();  
            spamprev = true;
                }
            }
        }
        if(Deathrise.Charred == true)
        {
            spamprev = false;
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();  
        }
        myAudioSource = GetComponent<AudioSource>();
        myAudioSource.volume = Player.volume;
        if(Player.Eleven == true)
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop(); 
        }
    }
}
