using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    Rigidbody m_Rigidbody;
    AudioSource myAudioSource;
    public static bool Online = false;
    public static bool crankitup = false;
    public static bool lavatime = false;
    public static bool lavatiles = false;
    public static bool buttongates = false;
    public static bool YourBluenow = false;
    public static bool ismoving = false;
    public static bool ban1 = false;
    public static bool ban2 = false;
    public static bool ban3 = false;
    public static bool cantstopthis = false;
    public static bool burninghigher = false;
    public static bool YourHOTnow = false;
    public static bool riskreward = false;
    public static bool swapstoleagain = false;
    public static bool SwapsideB = false;
    public static bool Flickerbar = false;
    public static bool audio = false;
    public static bool Audioset = false;
    public static bool Eleven = false;
    public static float PlaYer = 0;
    public static float Ascents = 0;
    public static float BestAscents = 0;
    public static float choice1 = 0;
    public static float choice2 = 0;
    public static float choice3 = 0;
    public static float optionlock = 0;
    public static float volume = 0.7f;
    private bool choicelock = false;
    private bool deathlock = false;
    private bool singleuse = false;
    private bool dualcheck = false;
    private bool firstrun = true;
    
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(-0.14f,-7.95f,12.47f);
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Rigidbody.constraints =  
            RigidbodyConstraints.FreezeRotation;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
           if(Player.SwapsideB == true)
            {
                SwapsideB = false;
            }
            else
            {
                SwapsideB = true;
            }
        }
        if(Player.choice1 == 3)
        {
            optionlock = 0;
        }
        if(Player.choice2 == 3)
        {
            optionlock = 0;
        }
        if(Player.choice3 == 3)
        {
            optionlock = 0;
        }
        if(optionlock == 1)
        {
            ban1 = true;
            
        }
        else
        {
            ban1 = false;
        }
        if(optionlock == 2)
        {
            ban2 = true;
          
        }
        else
        {
            ban2 = false;
        }
        if(optionlock == 3)
        {
            ban3 = true;
            
        }
        else
        {
            ban3 = false;
        }
        if(Gate.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(Swapgate.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(Swapgate2.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(SwapgateBside.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(Gate2.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(Gate3.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(Gate4.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(Gate5.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(Gate6.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        if(Gate7.Stun == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
        }
        PlaYer = gameObject.transform.position.y;
        if (Input.GetKeyDown(KeyCode.W))
        {
            if(Audioset == false){
            if(Gate.Stun == false){
                if(firstrun == true){
                if(Eleven == true)
                    {
                        UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,5.0f+(Ascents-11)*0.1f,0f);
            ismoving = true;
                    }
                    else{
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,5.0f,0f);
            ismoving = true;
                    }
                }
                    else
                    {
                        if(Player.Online == true){
                        if(Player.Ascents < 2)
                        {
                            if(Eleven == true)
                    {
                        UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,5.0f+(Ascents-11)*0.1f,0f);
            ismoving = true;
                    }
                    else{
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,7.5f,0f);
            ismoving = true;
                    }
                        }
                        else
                        {
                            if(Eleven == true)
                    {
                        UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,5.0f+(Ascents-11)*0.1f,0f);
            ismoving = true;
                    }
                    else{
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,5.0f,0f);
            ismoving = true;
                    }
                        }
                        }
                        else
                        {
                            if(Eleven == true)
                    {
                        UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,5.0f+(Ascents-11)*0.1f,0f);
            ismoving = true;
                    }
                    else{
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,5.0f,0f);
            ismoving = true;
                    }
                        }
                    }
            }
            }
            else
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,2.0f,0f);
            ismoving = true; 
            }
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if(Icantturnitoff.breakless == false){
                if(Icantturnitoff2.breakless == false){
                    if(Icantturnitoff3.breakless == false){
                        if(Icantturnitoff4.breakless == false){
                            if(Icantturnitoff5.breakless == false){
                                if(Icantturnitoff6.breakless == false){
                                    if(Icantturnitoff7.breakless == false){
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            ismoving = false;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if(Player.Online == false){
                if(Player.Audioset == false){
            if(Mathf.Round(PlaYer) == 7)
            {
                myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();
            audio = true;
            Player.Online = true;
            gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
            }
            if(Mathf.Floor(PlaYer) == 12)
            {
                Player.Online = true;
                gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
            }
            if(Mathf.Floor(PlaYer) == 1)
                {
                    Audioset = true;
                    gameObject.transform.position = new Vector3(-123.73f,1f,12.17f);
                }
                }
                else
                {
                    //volume = PlaYer*0.1f;
                    if(Player.ismoving == false)
                    {
                        if (Input.GetKeyDown(KeyCode.Space))
                        {
                            if(dualcheck == true){
                            Audioset = false;
                            gameObject.transform.position = new Vector3(-0.14f,-7.95f,12.47f);
                            }
                            else
                            {
                                dualcheck = true;
                            }
                        }
                        }
                }
            }
        }
        if(Player.Online == false){
        if (PlaYer >= 15.1)
        {
            gameObject.transform.position = new Vector3(-0.14f,-7.95f,12.47f);
        }
        }
        else
        {
            if (PlaYer >= 28.55007)
        {
            if(PlaYer < 777){
            Player.crankitup = true;
            Player.Ascents = Player.Ascents + 1;
            singleuse = false;
            Player.optionlock = Random.Range(1,4);
            gameObject.transform.position = new Vector3(-0.14f,777f,12.47f);
            }

        }
        }
        if(Crank.choicetime == true)
        {
            if(CinematicText.Shopgone == true)
            {
                choicelock = true;
                Crank.choicetime = false;
                    Player.crankitup = false;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
            }
            if(Player.Eleven == false){
            if(choicelock == false){
            gameObject.transform.position = new Vector3(386.2f,-8.71f,12.47f);
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,0f,0f);
            choicelock = true;
            }
            if(PlaYer >= 15.5)
            {
                gameObject.transform.position = new Vector3(386.2f,-8.71f,12.47f);
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if(choice1 == 3)
                {
                    if(choice2 == 3)
                    {
                        if(choice3 == 3)
                        {
                            if(Mathf.Round(PlaYer) == 5)
                            {
                                Eleven = true;
                                gameObject.transform.position = new Vector3(386.2f,-9998.71f,12.47f);
                            }
                        }
                    }
                }
                if(Player.Ascents == 1){
                if(Mathf.Round(PlaYer) == 13)
                {
                    Player.lavatime = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                }
                }
                else
                {
                    if(ban1 == false){
                   if(choice1 == 0)
                    {
                        if(Mathf.Round(PlaYer) == 13)
                {
                    lavatiles = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice1 = 1;
                }
                    } 
                    if(Mathf.Round(PlaYer) == 13)
                        {
                            if(choice1 == 1)
                            {
                                if(singleuse == false){
                                cantstopthis = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice1 = 2;
                                }
                            }
                            if(choice1 == 2)
                            {
                                if(singleuse == false){
                                riskreward = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice1 = 3;
                                }
                            }
                        }
                    }
                    if(ban2 == false){
                    if(Mathf.Round(PlaYer) == 8){
                    if(choice2 == 0)
                    {
                        buttongates = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice2 = 1;
                    }
                    if(choice2 == 1)
                            {
                                if(singleuse == false)
                                {
                                    burninghigher = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice2 = 2;
                                }
                            }
                            if(choice2 == 2)
                            {
                                if(singleuse == false)
                                {
                                    swapstoleagain = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice2 = 3;
                                }
                            }
                    }
                    }
                    if(ban3 == false){
                    if(Mathf.Round(PlaYer) == 2)
                    {
                        if(choice3 == 0)
                        {
                            YourBluenow = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice3 = 1;
                        }
                        if(choice3 == 1)
                            {
                                if(singleuse == false)
                                {
                                    YourHOTnow = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice3 = 2;
                                }
                            }
                            if(choice3 == 2)
                            {
                                if(singleuse == false)
                                {
                                    Flickerbar = true;
                    Crank.choicetime = false;
                    Player.crankitup = false;
                    singleuse = true;
                    gameObject.transform.position = new Vector3(139.37f,-37.85f,12.47f);
                    choice3 = 3;
                                }
                            }
                    }
                    }
                }
            }
        }
        }
        else
        {
            choicelock = false;
        }
        if(Deathrise.Charred == true)
        {
            gameObject.transform.position = new Vector3(540.08f,gameObject.transform.position.y,12.39f);
            if(deathlock == false)
            {
                myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();
            gameObject.transform.position = new Vector3(540.08f,-7.66f,12.39f);
            deathlock = true;
            }
            if(PlaYer >= 15.18)
            {
                gameObject.transform.position = new Vector3(540.08f,-7.66f,12.39f);
            }
            if (Input.GetKeyDown(KeyCode.Space))
        {
            if(Mathf.Round(PlaYer) == 13)
            Application.Quit();
            if(Mathf.Round(PlaYer) == 8)
                {
                    if(Ascents >= BestAscents)
                    BestAscents = Ascents;
                    Ascents = 0;
                    Online = false;
                    lavatime = false;
                    Deathrise.Charred = false;
                    gameObject.transform.position = new Vector3(-0.14f,-7.95f,12.47f);
                    choice1 = 0;
                    lavatiles = false;
                    choice2 = 0;
                    buttongates = false;
                    choice3 = 0;
                    YourBluenow = false;
                    cantstopthis = false;
                    burninghigher = false;
                    YourHOTnow = false;
                    riskreward = false;
                    swapstoleagain = false;
                    Flickerbar = false;
                    audio = false;
                    Eleven = false;
                    firstrun = false;
                }
        }
            
        }
        else
        deathlock = false;
        if(Jarvisactivatespeedgear.SPEEDTIME == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,9.0f,0f);
            Jarvisactivatespeedgear.SPEEDTIME = false;
        }
        if(Jarvisactivatespeedgear2.SPEEDTIME == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,9.0f,0f);
            Jarvisactivatespeedgear2.SPEEDTIME = false;
        }
        if(Jarvisactivatespeedgear3.SPEEDTIME == true)
        {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0f,9.0f,0f);
            Jarvisactivatespeedgear3.SPEEDTIME = false;
        }
        if(Player.Ascents >= 7)
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();
        }
        if(Player.ismoving == true)
        {
            dualcheck = false;
        }
        if(Player.Audioset == true)
        {
            volume = PlaYer*0.1f;
                                if(PlaYer >= 10)
                    {
                        gameObject.transform.position = new Vector3(-123.73f,1f,12.17f);
                    }
        }
        myAudioSource = GetComponent<AudioSource>();
        myAudioSource.volume = Player.volume;
    }
}
