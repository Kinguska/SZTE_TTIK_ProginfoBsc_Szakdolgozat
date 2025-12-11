using System;
using System.Collections;
using System.Collections.Generic;
using System.Timers;
using UnityEngine;

public class SpikeMoving : MonoBehaviour
{
    //public GameObject[] spikes;
    float time = 0.0f;
    float timeToMove = 6.0f;
    bool up = true;
    public GameObject spike;
    Rigidbody2D rb;
    
    // Start is called before the first frame update
    void Start()
    {
        //spikes = GameObject.FindGameObjectsWithTag("spike");
        spike = this.gameObject;
        rb = spike.GetComponent<Rigidbody2D>();
        Up();
    }

    void Up()
    {
        rb.velocity = new Vector2(0, 0.5f);
    }
    
    void Stay()
    {
        rb.velocity = new Vector2(0, 0);
    }

    void BackDown()
    {
        rb.velocity = new Vector2(0, -0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        if (time > timeToMove)
        {
            Stay();
            
            if (up)
            {
                BackDown();
                up = false;
            }
            else
            {
                Up();
                up = true;
            }
            time = 0.0f;
        }
        
        if (time > timeToMove - 2f)
        {
            Stay();
        }
    }
}
