using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorMoving : MonoBehaviour
{
    DoorOpener doorOpener;
    Animator animator;
    MenuManager menuManager;
    GameObject player;
    GameObject door;
    CompletedLevel completedLevel;
    
    AudioManager audioManager;
    bool firstTime = true;
    bool firstTimeLevelComplete = true;
    
    // Start is called before the first frame update
    void Start()
    {
        doorOpener = GameObject.FindWithTag("switch").GetComponent<DoorOpener>();
        animator = GetComponent<Animator>();
        menuManager = GameObject.Find("GameManager").GetComponent<MenuManager>();
        player = GameObject.Find("Player");
        door = GameObject.FindWithTag("door");
        completedLevel = GameObject.Find("Canvas (1)").GetComponent<CompletedLevel>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!doorOpener.SwitchTurned())
        {
            return;
        }

        if (firstTime)
        {
            animator.SetTrigger("DoorOpen");
            firstTime = false;
            audioManager.PlaySFX(audioManager.doorOpenSFX);
        }
        
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("DoorOpen") && player.transform.position.x >= door.transform.position.x - 1.5f)
        {
            StartCoroutine(WaitAndLoadNextLevel(1));
        }
    }
    
    IEnumerator WaitAndLoadNextLevel(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        //menuManager.LevelCompleted();
        if (SceneManager.GetActiveScene().buildIndex == 6 && firstTimeLevelComplete)
        {
            //Game completed scene
            StartCoroutine(DelayPause(3f));
            firstTime = false;
            audioManager.PlaySFX(audioManager.levelCompleteSFX, 0.4f);
            audioManager.music.Stop();
            SceneManager.LoadScene(7);
        }
        else
        {
            completedLevel.levelCompleteUI.SetActive(true);
        }
    }
    
    IEnumerator DelayPause(float delay)
    {
        yield return new WaitForSeconds(delay);
        audioManager.sfx.Stop();
    }
    
}
