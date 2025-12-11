using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class SawMoving : MonoBehaviour
{
    float speed = 2.0f;
    float rotationSpeed = -1.0f;
    public GameObject saw;
    private Transform target;
    private Rigidbody2D rb;
    float timeSpendIdle = 0.0f;

    private bool right = true;
    
    AudioManager audioManager;
    bool isPlayerNear = false;
    AudioSource sawAudioSource;
    
    // Start is called before the first frame update
    void Start()
    {
        saw = this.gameObject;
        
        rb = saw.GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(speed, 0);
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        sawAudioSource = saw.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (speed == 0)
        {
            timeSpendIdle += Time.deltaTime;
            if (timeSpendIdle > 0.5f)
            {
                if (right)
                {
                    speed = -2.0f;
                    rotationSpeed = 1.0f;
                    right = false;
                }
                else
                {
                    speed = 2.0f;
                    rotationSpeed = -1.0f;
                    right = true;
                }
                timeSpendIdle = 0.0f;
            }
        }
        
        saw.transform.Rotate(0, 0, rotationSpeed);
        rb.velocity = new Vector2(speed, 0);
        
        isPlayerNear = false;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float distance = Vector2.Distance(saw.transform.position, player.transform.position);
            if (distance < 15.0f)
            {
                isPlayerNear = true;
            }
        }
        
        sawAudioSource = saw.GetComponent<AudioSource>();
        
        if (sawAudioSource == null)
        {
            return;
        }

        if (speed != 0 && !sawAudioSource.isPlaying && isPlayerNear)
        {
            sawAudioSource.PlayOneShot(audioManager.sawMoveSFX, 1.0f);
        }
        else if (speed == 0 || !isPlayerNear)
        {
            sawAudioSource.Stop();
        }
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.gameObject.CompareTag("sawPoint"))
        {
            if (right)
            {
                speed = 0;
                rotationSpeed = 0;
            }
            else
            {
                speed = 0;
                rotationSpeed = 0;
            }
        }
    }
}
