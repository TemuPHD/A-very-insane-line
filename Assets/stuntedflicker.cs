using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class stuntedflicker : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Stunted.shakup == true)
        {
            gameObject.transform.position = new Vector3(139.37f,Player.PlaYer,12.47f);
        }
        else
        {
            gameObject.transform.position = new Vector3(139.37f,Player.PlaYer+0.005f,-912.47f);
        }
    }
}
