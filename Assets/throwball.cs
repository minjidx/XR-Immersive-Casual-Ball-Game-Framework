using System.Collections;
using System.Collections.Generic;
using UnityEngine;


using Microsoft;
using Microsoft.MixedReality.Toolkit.Utilities;
using Microsoft.MixedReality.Toolkit.Input;


public class throwball : MonoBehaviour
{

    public GameObject head;
    public Vector3 headVec;   //머리 위치

    public GameObject ball;
    public Rigidbody ball_rigid; //공 리지드바디

    public float ballspeed;

    public GameObject hand;
    public Vector3 handpositoin;
    
    
  

    void Start()
    {
        ballspeed = 3f;
        head = GameObject.FindWithTag("head");
        headVec = head.transform.position;
        // ball = Resources.Load("ball2") as GameObject;
        hand = GameObject.Find("cs").GetComponent<HandTracking>().indexObject;

       
        //handpositoin = GameObject.Find("cs").GetComponent<HandTracking>().pose.Position;

    }

    // Update is called once per frame
    void Update()
    {
        handpositoin = GameObject.Find("cs").GetComponent<HandTracking>().indexObject.transform.position;
        //Debug.Log(handpositoin);
    }

    public void aaa()
    {
        ball.GetComponent<Rigidbody>().AddForce(transform.forward * ballspeed, ForceMode.Impulse);

        Debug.Log("throw");
    }



    public void ballthrow()
    {     
       // if(handpositoin.y > headVec.y + 0.05f)
        if(handpositoin.y > 0.75f)
        {
            ball.GetComponent<Rigidbody>().AddForce((transform.forward + new Vector3 (0.0f ,0.2f ,0.0f)) * ballspeed, ForceMode.Impulse);
            Debug.Log(handpositoin + "up");
        }

       
        //else if (handpositoin.y <= headVec.y + 0.05f || handpositoin.y >= headVec.y  - 0.05f)
        else if (handpositoin.y <= 0.75f && handpositoin.y >= -0.2f)
        {
            ball.GetComponent<Rigidbody>().AddForce(transform.forward * ballspeed, ForceMode.Impulse);
            Debug.Log(handpositoin + "throw");
        }


        //else if (handpositoin.y < headVec.y - 0.05f)
        else if (handpositoin.y < -0.2f)
        {
            ball.GetComponent<Rigidbody>().AddForce((transform.forward + new Vector3(0.0f, -0.2f, 0.0f)) * ballspeed, ForceMode.Impulse);
            Debug.Log(handpositoin + "down");
        }
    }
}
