using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ButtonMoving : MonoBehaviour
{
    Animator animator;
    internal bool buttonPressed = false;
    internal int buttonPresserCount = 0;
    public GameObject[] activeLaser;
    public GameObject[] inactiveLaser;
    AudioManager audioManager;
    
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        //activeLaser = GameObject.FindGameObjectsWithTag("activeLaser");
        //inactiveLaser = GameObject.FindGameObjectsWithTag("inactiveLaser");
    }
    
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Player") 
            || collision2D.gameObject.CompareTag("crate")) 
        {
            buttonPresserCount++;
        }
        
        if (!buttonPressed && buttonPresserCount > 0)
        {
            audioManager.PlaySFX(audioManager.buttonToLaserSFX, 0.5f);
            animator.SetBool("ButtonPressed", true);
            foreach (var laser in activeLaser)
            {
                laser.SetActive(false);
            }
            foreach (var laser in inactiveLaser)
            {
                laser.SetActive(true);
            }
            
            buttonPressed = true;
        }
    }
    

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") 
             || other.gameObject.CompareTag("crate"))
        {
            buttonPresserCount--;
        }
        
        if (buttonPressed && buttonPresserCount == 0)
        {
            animator.SetBool("ButtonPressed", false);
            foreach (var laser in activeLaser)
            {
                laser.SetActive(true);
            }
            foreach (var laser in inactiveLaser)
            {
                laser.SetActive(false);
            }
            
            buttonPressed = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
