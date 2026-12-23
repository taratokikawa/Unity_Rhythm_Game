using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hitScript : MonoBehaviour
{
    public bool canBePressed;
    public KeyCode keyToPress;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(keyToPress))
        {
            if(canBePressed)
            {
                gameObject.SetActive(false);

                //GameManager.instance.NoteHit();

                if((transform.position.y > -2.5) || (transform.position.y < -3.5))
                {
                    Debug.Log("Bad");
                    GameManager.instance.BadHit();
                }
                else if((transform.position.y > -2.2) || (transform.position.y < -3.2))
                {
                    Debug.Log("Ok");
                    GameManager.instance.OkHit();
                }
                else
                {
                    Debug.Log("Perfect");
                    GameManager.instance.PerfectHit();

                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Activator")
        {
            canBePressed = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.tag == "Activator")
        {
            if(gameObject.transform.position.y < -5)
            {
            canBePressed = false;
            GameManager.instance.NoteMiss();
            }
        }
    }
}
