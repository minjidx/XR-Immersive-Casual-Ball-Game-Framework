using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft;
using Microsoft.MixedReality.Toolkit.Utilities;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Physics;



public class prefabtest_cs : MonoBehaviour
{

    public GameObject b_prefab;
    GameObject b_obj;
    GameObject hb_obj;
    Vector3 b_obj_pos = new Vector3(0.0f, 0.0f, 0.1f);

    public GameObject b_Ceiling;
    public Vector3 b_Ceiling_pos = new Vector3(0.0f, 0.8f, 0.0f);

    public List<GameObject> ballList = new List<GameObject>();
    public List<GameObject> hballList = new List<GameObject>();

    
    public bool b_create;
    public Rigidbody b_rigid;
    public Rigidbody hb_rigid;
    public int ballcount;


    public Vector3 hballvec;
    public Vector3 ballvec;
    public GameObject b_head;
    public Vector3 headvec;
    public Vector3 hb_Vec;
    public Vector3 b_Vec;
    public Vector3 pvec_ = new Vector3(0, 1.3f, 0);


    public AudioSource b_audios;

    void Start()
    {
    
        b_create = false;
        b_head = GameObject.FindWithTag("head");

        /*
        //b_audios = GameObject.AddComponent<AudioSource>();
        b_audios = gameObject.AddComponent<AudioSource>();
        b_audios.mute = false;
        b_audios.loop = false;
        b_audios.playOnAwake = false;
        */

        b_prefab = Resources.Load("ball2") as GameObject;
        //b_Ceiling = GameObject.FindWithTag("Ceiling");

        //b_prefab = Resources.Load("ball2") as GameObject;

        ballcount = ballList.Count;

        //b_obj = MonoBehaviour.Instantiate(b_prefab);
        //b_obj.name = "clone";

        //Vector3 b_obj_pos = new Vector3(0.0f, 0.0f, 0.1f);
        //b_obj.transform.position = b_obj_pos;
    }

    // Update is called once per frame
    void Update()
    {
        headvec = b_head.transform.position;
       // Debug.Log(headvec);

        /*

        if(b_create == true)
        {
            Debug.Log("create press");
            for (int i = 0; i < 30; i++)
            {
                //b_obj = MonoBehaviour.Instantiate(b_prefab) as GameObject;
                b_obj = MonoBehaviour.Instantiate(b_prefab, new Vector3(Random.Range(-0.2f, 0.2f), 2.0f, Random.Range(-0.2f, 0.2f)), Quaternion.identity) as GameObject;
                b_obj.name = "clone_ball" + i;
                b_obj.transform.position = b_obj_pos;

                //Instantiate(b_prefab, new Vector3(Random.Range(-0.1f, 0.1f),1, Random.Range(-0.1f, 0.1f)), Quaternion.identity);
                ballList.Add(b_obj.gameObject);
                //b_prefab.SetActive(false);

                Debug.Log(ballList.Count);

            }

            b_create = false;
        }

        */

        /*
         if (ballList.Count == 40)
         {

             b_Ceiling.SetActive(false);
         }
        */

        /*
        if(b_del == true)
        {
            for (int i = 0; i < 30; i++)
            {
                ballList.RemoveAt(i);
                Destroy(ballList[i]);
            }
            //ballList.RemoveRange(0, 30);
            b_del = false;
        }
        */

    }

    /*
    public void startv()
    {
        Debug.Log("create press");
        for (int i = 0; i < 20; i++)
        {
            headvec = b_head.transform.position;
            //b_obj = MonoBehaviour.Instantiate(b_prefab) as GameObject;
            //b_obj = MonoBehaviour.Instantiate(b_prefab, new Vector3(headvec.x + Random.Range(-0.1f, 0.1f), 2.0f, headvec.z + Random.Range(-0.1f, 0.1f)), Quaternion.identity) as GameObject;
            //b_obj = MonoBehaviour.Instantiate(b_prefab, b_head.transform.position, Quaternion.identity) as GameObject;
            b_obj = MonoBehaviour.Instantiate(b_prefab, new Vector3(1,1,1), Quaternion.identity) as GameObject;

            
            b_audios.Play();


            Debug.Log(new Vector3(headvec.x, 2.0f, headvec.z + 0.01f));
            //Debug.Log(new Vector3(headvec.x + Random.Range(-0.2f, 0.2f), 2.0f, headvec.z + Random.Range(-0.2f, 0.2f)));
            b_obj.name = "clone_ball" + i;
            //b_obj.transform.position = b_obj_pos;
            b_obj_pos = b_obj.transform.position;

            b_rigid = b_obj.GetComponent<Rigidbody>();
            //Instantiate(b_prefab, new Vector3(Random.Range(-0.1f, 0.1f),1, Random.Range(-0.1f, 0.1f)), Quaternion.identity);
            ballList.Add(b_obj.gameObject);
            
            
            ballvec = b_obj.transform.position;
            b_Vec = ballvec - headvec;

            b_rigid.AddForce(b_Vec, ForceMode.Impulse);
            //b_prefab.SetActive(false);

           // Debug.Log(ballList.Count);

          

        }

       
    }
    */

    public void startsv()
    {   
        for (int i = 0; i < 20; i++)
        {
            headvec = b_head.transform.position;
            //b_obj = MonoBehaviour.Instantiate(b_prefab, new Vector3(1, 1, 1), Quaternion.identity) as GameObject;
            //b_obj = MonoBehaviour.Instantiate(b_prefab, new Vector3(headvec.x + Random.Range(-0.01f, 0.01f), 2.0f, headvec.z + Random.Range(-0.01f, 0.01f)), Quaternion.identity) as GameObject;
            
            hb_obj = MonoBehaviour.Instantiate(b_prefab, headvec , Quaternion.identity) as GameObject;
            b_obj = MonoBehaviour.Instantiate(b_prefab, new Vector3(headvec.x + Random.Range(-0.001f, 0.001f), headvec.y+0.3f, headvec.z + Random.Range(-0.001f, 0.001f)), Quaternion.identity) as GameObject;
            //머리 위치에 프리팹 생성
            
            //오디오 플레이
            hb_obj.name = "clone_hball" + i;
            b_obj.name = "clone_ball" + i;
            ballList.Add(b_obj.gameObject);
            hballList.Add(hb_obj.gameObject);
            //리스트에 추가 
            
            hb_rigid = hb_obj.GetComponent<Rigidbody>();
            b_rigid = b_obj.GetComponent<Rigidbody>();
            //rigidbody 불러오기
            
            hballvec = hb_obj.transform.position;
            ballvec = b_obj.transform.position;
            //공 위치 
            hb_Vec = hballvec - headvec;
            b_Vec = ballvec - headvec;

            hb_rigid.AddForce(hb_Vec, ForceMode.Impulse);
            b_rigid.AddForce(b_Vec, ForceMode.Impulse);
            //힘 더해줌

        }
    }

    public void delv()
    {

        foreach (GameObject toDestroy in ballList) { Destroy(toDestroy); }
        foreach (GameObject toDestroy in hballList) { Destroy(toDestroy); }
        
        ballList.Clear();
        hballList.Clear();

        /*
        if (ballcount > 6)
        {
            for (int i = ballcount; i > 5; i--)
            {
                ballList.RemoveAt(i);
                Destroy(ballList[i]);
                Destroy(GameObject.Find(gameObject.name);
                Debug.Log(ballList.Count);
            }
            //ballList.RemoveRange(0, 30);
            
        }
         */


    }
}
