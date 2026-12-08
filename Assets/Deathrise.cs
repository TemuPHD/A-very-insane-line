using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Deathrise : MonoBehaviour
{
    Rigidbody m_Rigidbody;
    public static bool Charred = false;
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
        if(Player.lavatime == true)
        {
            if(Player.crankitup == false)
            {
                gameObject.transform.position = new Vector3(139.2f,gameObject.transform.position.y+0.015f+Lavarise.heatitup,13.4f);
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
    }
}
