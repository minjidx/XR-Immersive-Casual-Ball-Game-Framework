using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Microsoft;
using Microsoft.MixedReality.Toolkit.Utilities;
using Microsoft.MixedReality.Toolkit.Input;



public class HandTracking : MonoBehaviour
{
    public GameObject sphereMarker;
    public bool interactionStated;

    // GameObject thumbObject;
    public GameObject indexObject;
    public MixedRealityPose pose;



    // 색상 추출

    public bool istouch;

    public GameObject colorObj; //색이 바뀔 오브젝트

    void Start()
    {
        indexObject = Instantiate(sphereMarker, this.transform);
        interactionStated = false;

        istouch = false;
    }

    void Update()
    {
        indexObject.GetComponent<Renderer>().enabled = false;

        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, Handedness.Right, out pose))
        {
            
            indexObject.GetComponent<Renderer>().enabled = true;
            indexObject.transform.position = pose.Position;

        }

        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, Handedness.Left, out pose))
        {
            
            indexObject.GetComponent<Renderer>().enabled = true;
            indexObject.transform.position = pose.Position;
        }
        
        if(istouch == true)
        {
            C_touch();
        }
    }

    //오브젝트 터치한 경우 
    public void C_touch()
    {
        istouch = true;
        Debug.Log("touch");
        
        ScreenShotSpoid();
        Debug.Log("spoid");
    }

    //오브젝트 터치 X 
    public void C_touch_false()
    {
        istouch = false;
        Debug.Log("out");
    }

   

    public IEnumerator ScreenShotSpoid()
    {
        Texture2D tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        yield return new WaitForEndOfFrame();
        tex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        tex.Apply();

        Color color = tex.GetPixel((int)pose.Position.x, (int)pose.Position.y);


        colorObj.GetComponent<Renderer>().material.color = color;
    }

   
}
