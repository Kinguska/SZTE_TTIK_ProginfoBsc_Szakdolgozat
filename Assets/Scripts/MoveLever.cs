using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MoveLever : MonoBehaviour
{
    Animator animator;
    public GameObject player;
    bool playerNearLever = false;
    bool leverMoved = false;
    AudioManager audioManager;
    bool firsTime = true;
    
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.Find("Player");
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerNearLever && firsTime)
        {
            firsTime = false;
            audioManager.PlaySFX(audioManager.leverPullSFX, 0.6f);
            animator.SetTrigger("MoveLever");
            leverMoved = true;
        }
    }
    
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerNearLever = true;
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerNearLever = false;
        }
    }

    public bool LeverMoved()
    {
        return leverMoved;
    }
}
