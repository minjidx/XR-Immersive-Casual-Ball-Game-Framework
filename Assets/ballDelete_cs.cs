using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft;
using Microsoft.MixedReality.Toolkit.Utilities;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Physics;


public class ballDelete_cs : MonoBehaviour
{
    prefabtest_cs prefabtestcs;
    public List<GameObject> ballList1;

    public bool b_del;

    // Start is called before the first frame update
    void Start()
    {
        prefabtestcs = GameObject.Find("cs").GetComponent<prefabtest_cs>();
        ballList1 = prefabtestcs.ballList;

        b_del = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(b_del == true)
        {
            for (int i = 0; i < 30; i++)
            {
                ballList1.RemoveAt(i);
                Destroy(ballList1[i]);
            }
            //ballList.RemoveRange(0, 30);
            b_del = false;
        }
    }
}
