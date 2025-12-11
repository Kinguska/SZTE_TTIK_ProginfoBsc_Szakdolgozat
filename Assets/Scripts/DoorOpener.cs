using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    Animator animator;
    public GameObject player;
    bool playerNearSwitch = false;
    bool switchTurned = false;
    AudioManager audioManager;
    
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
        if (Input.GetKeyDown(KeyCode.E) && playerNearSwitch)
        {
            audioManager.PlaySFX(audioManager.doorOpenerSFX);
            animator.SetTrigger("TurnSwitch");
            switchTurned = true;
        }
    }
    
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerNearSwitch = true;
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerNearSwitch = false;
        }
    }

    public bool SwitchTurned()
    {
        return switchTurned;
    }
}
