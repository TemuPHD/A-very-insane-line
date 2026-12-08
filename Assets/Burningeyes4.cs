using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Burningeyes4 : MonoBehaviour
{
    Rigidbody m_Rigidbody;
    public static bool Reset = false;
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
            Deathrise.Charred = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Burnprime4.BURN == true)
        {
            gameObject.transform.position = new Vector3(139.35f,Burntileplace4.location,13.33f);
            StartCoroutine(WaitForFunction(0.5f));
        }
        else
        {
            gameObject.transform.position = new Vector3(-139.35f,-999,-99.33f);
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    Burnprime4.BURN = false;
    Burningeyes4.Reset = false;
}
}
