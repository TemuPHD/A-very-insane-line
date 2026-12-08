using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate5 : MonoBehaviour
{
    Rigidbody m_Rigidbody;
    private bool distancelock = false;
    private bool shattered = false;
    private float distance = 0;
    public static bool Stun = false;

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
            StartCoroutine(WaitForFunction(2));
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Player.buttongates == true)
        {
            if(Player.crankitup == false)
            {
                if(shattered == false){
                if(distancelock == false)
                {
                    distance = Random.Range(1,4);
                    distancelock = true;
                }
                gameObject.transform.position = new Vector3(139.35f,Button5.location+distance,13.33f);
                }
                else
                {
                    distancelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
                }
                if(Button5.OPENUP == true)
                {
                    Stun = false;
                    shattered = false;
                    distancelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
                }
            }
            else
            {
                Stun = false;
                shattered = false;
                distancelock = false;
            }
        }
        else
        {
            Stun = false;
            shattered = false;
            distancelock = false;
            gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f);
        }
        if(Deathrise.Charred == true)
        {
            Stun = false;
        }
        if(Button5.exist == false)
        {
           gameObject.transform.position = new Vector3(999.37f,-99.85f,99.47f); 
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    Stun = false;
}
}
