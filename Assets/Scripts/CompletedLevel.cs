using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CompletedLevel : MonoBehaviour
{
    //public bool levelCompleted = false;
    public GameObject levelCompleteUI;
    AudioManager audioManager;
    bool firstTime = true;
    
    // Start is called before the first frame update
    void Start()
    {
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (levelCompleteUI.activeSelf && firstTime)
        {
            StartCoroutine(DelayPause(3f));
            firstTime = false;
            audioManager.music.Stop();
            Time.timeScale = 0;
            audioManager.PlaySFX(audioManager.levelCompleteSFX, 0.4f);
        }
    }
    
    IEnumerator DelayPause(float delay)
    {
        yield return new WaitForSeconds(delay);
        audioManager.sfx.Stop();
    }
}
