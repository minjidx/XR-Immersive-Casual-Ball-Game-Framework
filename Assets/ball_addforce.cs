using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Microsoft;
using Microsoft.MixedReality.Toolkit.Utilities;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Physics;

public class ball_addforce : MonoBehaviour
{
    public Rigidbody b_rigid;
    public GameObject b_ball;

    public Vector3 ballVector;
    public Vector3 headVector = new Vector3(0.0f,-0.1f,0.1f);
    public Vector3 b_Vec;

    public GameObject b_Ceiling;
    public Vector3 b_Ceiling_pos;

    // Start is called before the first frame update
    void Start()
    {
        
        //b_Ceiling = GameObject.FindWithTag("Ceiling");
        //b_Ceiling.SetActive(true);
        //b_Ceiling_pos = new Vector3(0.0f, 0.8f, 0.0f);
        b_ball = Resources.Load("ball2") as GameObject;
        b_rigid = b_ball.GetComponent<Rigidbody>();
        ballVector = b_ball.transform.position;
        //ballVector = new Vector3(0.0f,3.0f,0.3f);
        b_Vec = ballVector - headVector;

       // b_rigid.AddForce(b_Vec);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        /*if (b_Ceiling.activeSelf == false )
        {
            b_rigid.AddForce(b_Vec, ForceMode.Impulse);
        }
        */
    }
}
