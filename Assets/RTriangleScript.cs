using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RTriangleScript : MonoBehaviour
{
    // Start is called before the first frame update
    Renderer ren;
    void Start()
    {
        ren=GetComponent<Renderer>();
        ren.material.color=Color.white;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.K))
        {
            ren.material.color=Color.blue;
        }
        if(Input.GetKeyUp(KeyCode.K))
        {
            ren.material.color=Color.white;
        }
    }
}
