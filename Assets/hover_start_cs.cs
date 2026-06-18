using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Microsoft;

using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Utilities;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Physics;


public class hover_start_cs : MonoBehaviour
{

    public GameObject b_Prefab; //프리팹 생성하기 위해 선언
    public GameObject d_Prefab; //duck프리팹 생성하기 위해 선언
    public bool b_enter; // 한번 충돌한 오브젝트 구분
    public bool b_size; // 공 크기 조절 (한번 충돌한 공은 다시 원래 크기로 변환)
    public bool b_dist;// 공 삭제 확인

    public GameObject head;

    public GameObject ball;
    public GameObject ball1;
    public GameObject duck;
    public GameObject Parent;

    public Vector3 headVec;   //머리 위치
    public Vector3 ballVec; //공 위치
    public Vector3 dVec;
    public float dista; //머리와 공의 거리 계산
    public Vector3 ballsc; //공 기본 스케일
    public Vector3 ParentVec; //부모객체의 위치

    public Rigidbody ball_rigid; //공 리지드바디
    public Rigidbody duck_rigid; //duck 리지드바디


    public int b_Timer; //경과 시간
    public float timeAfterSpawn;
    public float spawnMaxTime;
    public float delMinTime;
    public float sTime;

    public float CheckTime = 2.0f; //특정 시간

    public float Timer_Current;
    public float Time_start;
    public float Timer_Max;
    public bool isEnded;

    public int randomint;

    public List<GameObject> ballList = new List<GameObject>();
    public List<GameObject> duckList = new List<GameObject>();

   
    public TextMeshPro allballcount;
    public int ballcount;
    public int duckcount;
    public int allcount = 0;
    public string allcountstring;

    void Start()
    {

        spawnMaxTime = 0.6f; //스폰중일 때 간격 
        sTime = 2.0f; //잠깐 멈추는 시간
        //delMinTime = 20.0f; //삭제되는 시간 
        delMinTime = 200.0f; //삭제되는 시간 


        allballcount.text = allcount.ToString();
        allballcount.text = "0";

        head = GameObject.FindWithTag("head");
        
        
        //b_Prefab = Resources.Load("ball") as GameObject;
        b_Prefab = Resources.Load("ball2") as GameObject;
        d_Prefab = Resources.Load("Rubber_Duck") as GameObject;
        spawn();
    }

    // Update is called once per frame
    void Update()
    {
        headVec = head.transform.position;
        ballVec = ball.transform.position;
        //Parent.transform.position = head.transform.position;
        dista = Vector3.Distance(headVec, ballVec);
        // ball = MonoBehaviour.Instantiate(b_Prefab, new Vector3(headVec.x + Random.Range(-0.001f, 0.001f), headVec.y + 3f, headVec.z + Random.Range(-0.001f, 0.001f)), Quaternion.identity) as GameObject;
        timeAfterSpawn += Time.deltaTime;

        /*
        if (dista > 0.04f && b_enter == false && b_size == false)
        {
            adpor();
            basize();
            b_enter = true;
            b_size = true;
            // 공 크기 늘리기
        }
        */      

        if(timeAfterSpawn < sTime)
        {
            if (timeAfterSpawn >= spawnMaxTime)
            {
                spawn();
                
                ballList.Add(ball.gameObject);
               
            }                      
        }

        /*
        if (timeAfterSpawn > sTime)
        {
            Parent.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        }
        */

        if (timeAfterSpawn >= delMinTime)
        {
            timeAfterSpawn = 0;
            foreach (GameObject toDestroy in ballList) { Destroy(toDestroy); }
            foreach (GameObject toDestroy in duckList) { Destroy(toDestroy); }
            ballList.Clear();
            duckList.Clear();
            spawn(); //공을 전부 삭제하면 오류가 생기기 때문에 새로 하나 생성한다.
        }


    }



    public void spawn()
    {
        randomint = Random.Range(1, 5); //랜덤 int 값을 준다.
        ball = MonoBehaviour.Instantiate(ball, new Vector3(headVec.x, headVec.y + 0.4f, headVec.z + 0.5f), Quaternion.identity) as GameObject;
        duck = MonoBehaviour.Instantiate(duck, new Vector3(headVec.x, headVec.y + 0.4f, headVec.z + 0.5f), Quaternion.identity) as GameObject;
        ballList.Add(ball.gameObject);
        duckList.Add(duck.gameObject);
        b_enter = false;
        ball.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value, 1.0f);
        duck.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value, 1.0f);







        //ball = MonoBehaviour.Instantiate(b_Prefab, new Vector3(headVec.x + Random.Range(-0.001f, 0.001f), headVec.y + 0.3f, headVec.z + Random.Range(-0.001f, 0.001f)), Quaternion.identity) as GameObject;
        randomint = Random.Range(1, 5); //랜덤 int 값을 준다.
        ball = MonoBehaviour.Instantiate(ball, new Vector3(headVec.x, headVec.y + 0.4f, headVec.z + 0.5f), Quaternion.identity) as GameObject;
        duck = MonoBehaviour.Instantiate(duck, new Vector3(headVec.x, headVec.y + 0.4f, headVec.z + 0.5f), Quaternion.identity) as GameObject;
        ballList.Add(ball.gameObject);
        duckList.Add(duck.gameObject);
        b_enter = false;
        ball.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value, 1.0f);
        duck.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value, 1.0f);
        

        for (int i = 0; i < randomint; i++)
        {
            ball.transform.localScale = new Vector3(ball.transform.localScale.x + 0.1f, ball.transform.localScale.y + 0.1f, ball.transform.localScale.z + 0.1f);
            duck.transform.localScale = new Vector3(duck.transform.localScale.x + 0.1f, duck.transform.localScale.y + 0.1f, duck.transform.localScale.z + 0.1f);
        }
        // ballsc = ball.transform.localScale;


        ballcount = ballList.Count;
        duckcount = duckList.Count;
        allcount = ballcount + duckcount;
        allcountstring = allcount.ToString();

        allballcount.text = allcountstring;

        //ball.transform.SetParent(Parent.transform, false);
        //duck.transform.SetParent(Parent.transform, false);
        
        //스폰 할때 바로 addforce
        adpor();
       // ballsize();
        b_enter = true;
        b_size = true;
        baownsize();
    }


   
    public void b_addforce()
    {
        ball_rigid = ball.GetComponent<Rigidbody>();

        dVec = ballVec - headVec; //방향 벡터
        dVec.Normalize(); //단위벡터 
        ball_rigid.AddForce(dVec, ForceMode.Impulse);
    }


    public void adpor()
    {
        ball_rigid = ball.GetComponent<Rigidbody>();
        duck_rigid = duck.GetComponent<Rigidbody>();
        Vector3 f_dir = -(head.transform.forward); //head 전방 값 가져오기

        f_dir.Normalize();
        ball_rigid.AddForce(f_dir * 50.0f);
        duck_rigid.AddForce(f_dir * 50.0f);
        
    }

    public void throwball()
    {
        Debug.Log("throw");
        ball_rigid = ball.GetComponent<Rigidbody>();
        duck_rigid = duck.GetComponent<Rigidbody>();
        Vector3 f_dir = head.transform.forward; //head 전방 값 가져오기
        
        ball_rigid.AddForce(f_dir * 50.0f);
    }

  

    public void ballsize()
    {
        ball.transform.localScale = new Vector3(ball.transform.localScale.x + 0.5f, ball.transform.localScale.y + 0.5f, ball.transform.localScale.z + 0.5f);
    }

    public void basize()
    {
        randomint = Random.Range(1, 5); //랜덤 int 값을 준다.

        for (int i = 0; i < randomint; i++)
        {
            ball.transform.localScale = new Vector3(ball.transform.localScale.x + 0.1f, ball.transform.localScale.y + 0.1f, ball.transform.localScale.z + 0.1f);
            
        }

    }

    public void baownsize()
    {
        ball.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        duck.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        b_size = false;
    }

    public void balldistory()
    {
        Destroy(ball, 40.0f);
        b_dist = true;
    }


    
  
 
}