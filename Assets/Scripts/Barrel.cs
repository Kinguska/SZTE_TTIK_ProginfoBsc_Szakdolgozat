using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Barrel : MonoBehaviour
{
    BarrelExplosion barrelExplosion;
    ShootingWithCursor playerShooting;
    
    // Start is called before the first frame update
    void Start()
    {
        barrelExplosion = gameObject.GetComponentInChildren<BarrelExplosion>();
        playerShooting = GameObject.Find("RotatePoint").GetComponent<ShootingWithCursor>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("bigBullet"))
        {
            barrelExplosion.Explode();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("bigBullet"))
        {
            barrelExplosion.Explode();
            playerShooting.DestroyFire();
        }
    }
}
