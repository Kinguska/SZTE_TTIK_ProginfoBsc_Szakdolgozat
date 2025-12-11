using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeMovinFromUp : MonoBehaviour
{
    float time = 0.0f;
    float timeToMove = 6.0f;
    bool down = true;
    public GameObject spike;
    Rigidbody2D rb;
    bool firstMove = true;
    
    // Start is called before the first frame update
    void Start()
    {
        spike = this.gameObject;
        rb = spike.GetComponent<Rigidbody2D>();
        Stay();
    }
    
    void Down()
    {
        rb.velocity = new Vector2(0, -0.5f);
    }
    
    void Stay()
    {
        rb.velocity = new Vector2(0, 0);
    }
    
    void BackUp()
    {
        rb.velocity = new Vector2(0, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
        time += Time.deltaTime;
        
        if (time >= timeToMove)
        {
            if (down)
            {
                Down();
                down = false;
            }
            else
            {
                BackUp();
                down = true;
            }
            time = 0.0f;
        }
        
        if (time > timeToMove - 2f)
        {
            Stay();
        }
    }
}
