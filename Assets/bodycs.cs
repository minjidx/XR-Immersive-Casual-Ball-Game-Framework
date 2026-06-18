using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Utilities;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Physics;


public class bodycs : MonoBehaviour
{
    public GameObject body;
    public GameObject body_head;
    Vector3 body_pos;
    Vector3 head_pos;

    // Start is called before the first frame update
    void Start()
    {

        body = GameObject.FindWithTag("body");
        body_head = GameObject.FindWithTag("head");
    }

    // Update is called once per frame
    void Update()
    {
        head_pos = body_head.transform.position;
        body.transform.position = new Vector3(head_pos.x, head_pos.y-0.5f, head_pos.z);
    }
}
