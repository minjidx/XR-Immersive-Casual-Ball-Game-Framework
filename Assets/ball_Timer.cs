using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ball_Timer : MonoBehaviour
{
    public int Timer;

    // Start is called before the first frame update
    void Start()
    {
        Timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        sTimer();
    }

    public void sTimer()
    {
        Timer = Timer + 1;
    }
}
