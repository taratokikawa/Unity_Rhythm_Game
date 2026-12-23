using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class UTriangleScript : MonoBehaviour
{
    Renderer ren;
    void Start()
    {
        ren=GetComponent<Renderer>();
        ren.material.color=Color.white;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            ren.material.color=Color.blue;
        }
        if(Input.GetKeyUp(KeyCode.F))
        {
            ren.material.color=Color.white;
        }
    }
}
