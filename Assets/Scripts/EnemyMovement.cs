using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 1.5f;
    public bool isFacingRight = true;
    
    public GameObject point1;
    public GameObject point2;
    
    private Transform target;
    public Rigidbody2D rb;
    
    Animator animator;
    
    ShootingWithCursor shootingWithCursor;
    EnemyShooting enemyShooting;
    AudioManager audioManager;
    AudioSource enemyAudioSource;
    bool isPlayerNear = false;
    
    // Start is called before the first frame update
    void Start()
    {
        //point1 = GameObject.Find("enemyPoint1");
        //point2 = GameObject.Find("enemyPoint2");
        //target = point2.transform;
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(speed, 0);
        
        animator = GetComponent<Animator>();
        shootingWithCursor = GameObject.Find("RotatePoint").GetComponent<ShootingWithCursor>();
        enemyShooting = GetComponentInChildren<EnemyShooting>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        enemyAudioSource = gameObject.GetComponent<AudioSource>();
        isFacingRight = transform.localScale.x > 0;
    }

    // Update is called once per frame
    void Update()
    {
        isFacingRight = transform.localScale.x > 0;
        
        if (isFacingRight)
        {
            rb.velocity = new Vector2(speed, 0);
        }
        else
        {
            rb.velocity = new Vector2(-speed, 0);
        }
        
        enemyAudioSource = gameObject.GetComponent<AudioSource>();
        isPlayerNear = false;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float distance = Vector2.Distance(gameObject.transform.position, player.transform.position);
            if (distance < 20.0f)
            {
                isPlayerNear = true;
            }
        }
        
        if (enemyAudioSource == null)
        {
            return;
        }
        
        if (!enemyAudioSource.isPlaying && speed != 0 && isPlayerNear)
        {
            enemyAudioSource.volume = 0.4f;
            enemyAudioSource.PlayOneShot(audioManager.enemyWalkSFX, 0.4f);
        }
        else if (speed == 0 || !isPlayerNear)
        {
            enemyAudioSource.Stop();
        }
    }
    
    public void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("bullet") || other.gameObject.CompareTag("bigBullet"))
        {
            speed = 0;
            rb.velocity = new Vector2(0, 0);
            enemyShooting.Dying();
            enemyShooting.canFire = false;
            animator.SetTrigger("Die");
            shootingWithCursor.DestroyFire();
            enemyAudioSource.Stop();
            StartCoroutine(WaitAndDisable(1f));
        }
        if (other.gameObject.CompareTag("enemyPoint"))
        {
            if (isFacingRight)
            {
                Flip();
                rb.velocity = new Vector2(-speed, 0);
            }
            else
            {
                Flip();
                rb.velocity = new Vector2(speed, 0);
            }
        }
    }
    
    private IEnumerator WaitAndDisable(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        speed = 1.5f;
        if (!isFacingRight || transform.localScale.x < 0)
        {
            Flip();
            isFacingRight = true;
        }
        gameObject.SetActive(false);
    }
}
