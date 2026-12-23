using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LTriangleScript : MonoBehaviour
{
    Renderer ren;
    void Start()
    {
        ren=GetComponent<Renderer>();
        ren.material.color=Color.white;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.D))
        {
            ren.material.color=Color.blue;
        }
        if(Input.GetKeyUp(KeyCode.D))
        {
            ren.material.color=Color.white;
        }
    }
}
