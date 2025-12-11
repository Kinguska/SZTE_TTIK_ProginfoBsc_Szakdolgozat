using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrelExplosion : MonoBehaviour
{
    Animator animator;
    public GameObject barrel;
    AudioManager audioManager;
    //bool isExploding = false;
    
    
    // Start is called before the first frame update
    void Start()
    {
        barrel = transform.parent.gameObject;
        animator = GetComponent<Animator>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    internal void Explode()
    {
        animator.SetTrigger("Explode");
        
        StartCoroutine(WaitUntilDisable(1.02f));
    }
    
    private IEnumerator WaitUntilDisable(float waitTime)
    {
        audioManager.PlaySFX(audioManager.barrelExplodeSFX, 0.6f);
        yield return new WaitForSeconds(waitTime);
        barrel.SetActive(false);
    }
}
