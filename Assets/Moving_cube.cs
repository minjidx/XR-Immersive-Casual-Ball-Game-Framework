using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moving_cube : MonoBehaviour
{

    public float _line_width = 0.005f;
    public LineRenderer _Line;

    public GameObject _Sphere_Start_;
    public GameObject _Sphere_End_;

    public Vector3 _start_pos;
    public Vector3 _end_pos;
    public Vector3 sumVec;


    public Vector3 ddd_vector = Vector3.zero;

    public Vector3 _dirVector = Vector3.zero;

    public bool _isEnter;

    void Start()
    {
        _Line = gameObject.GetComponent<LineRenderer>();
        _Line.startWidth = _line_width;
        _Line.endWidth = _line_width;

        _isEnter = false;

        _start_pos = _Sphere_Start_.transform.position;
        //_start_pos = new Vector3(0.0f,0.0f, -0.5f);
        _end_pos = _Sphere_End_.transform.position;
        sumVec = new Vector3(1, 1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (_isEnter == true)
        {
            _Line.SetPosition(0, _start_pos);
            _Line.SetPosition(1, _end_pos);
        }


        else if (_isEnter == false)
        {
            _end_pos = _Sphere_End_.transform.position;
            _Line.SetPosition(1, _end_pos);

            Vector3 a = _end_pos - _start_pos;
            //Vector3 b = a - new Vector3 (0.9f, 0.9f, 0.9f);
            _dirVector = a;

           Debug.Log(_dirVector);
        }

    }
}
