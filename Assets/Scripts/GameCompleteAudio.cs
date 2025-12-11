using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameCompleteAudio : MonoBehaviour
{
    AudioManager audioManager;
    
    // Start is called before the first frame update
    void Start()
    {
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        audioManager.PlaySFX(audioManager.victorySFX, 0.6f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
