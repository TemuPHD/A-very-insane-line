using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swapgate3 : MonoBehaviour
{
    Rigidbody m_Rigidbody;
    private bool placelock;
    private bool shattered = false;
    public static float location;
    public static bool Stun = false;
    private bool existlock = false;
    public static bool exist = false;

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
            Stun = true;
            shattered = true;
            StartCoroutine(WaitForFunction(1));
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Player.swapstoleagain == true)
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
                    location = Random.Range(-12,28);
                    placelock = true;
                }
                if(shattered == false){
                if(Player.SwapsideB == false)
                {
                    gameObject.transform.position = new Vector3(139.35f,(location*2)-1,13.33f);
                }
                else
                {
                    gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f); 
                }
                }
                else
                {
                    placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f); 
                }
                }
                else
                {
                    Stun = false;
                shattered = false;
               placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f); 
                }
            }
            else
            {
                existlock = false;
                exist = false;
                Stun = false;
                shattered = false;
               placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f); 
            }
        }
        else
        {
            existlock = false;
                exist = false;
            Stun = false;
                shattered = false;
            placelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    Stun = false;
}
}
