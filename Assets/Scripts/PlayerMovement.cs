using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    public ScoreManager scoreManager;
    
    public float speed = 5f;
    public float jumpForce = 7f;
    bool isjumping = false;
    public float climbSpeed = 3f;
    
    private BoxCollider2D boxCollider;
    public LayerMask groundLayers;
    public Transform groundCheck;
    
    public LayerMask ladderLayers;
    public Transform ladderCheck;
    bool isClimbing = false;
    bool ladder = false;
    
    public LayerMask floorLayers;
    
    public LayerMask objectLayers;
    public LayerMask leverLayers;
    
    int ctrlCount = 0;
    
    public bool facingRight = true; 
    
    Vector2 startPos;
    
    bool isDying = false;
    
    AudioManager audioManager;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        //boxCollider = GetComponent<BoxCollider2D>();
        startPos = transform.position;
        
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
        if (horizontal != 0 && IsGrounded() && !isjumping && !isDying && !isClimbing)
        {
            if (!audioManager.runSourceSFX.isPlaying)
            {
                audioManager.runSourceSFX.PlayOneShot(audioManager.runSFX, 2.5f);
            }
        }
        else if (horizontal == 0 || !IsGrounded() || isjumping || isDying || isClimbing)
        {
            audioManager.runSourceSFX.Stop();
        }
        
        if(Input.GetButtonDown("Jump") && IsGrounded())
        {
            audioManager.sfx.PlayOneShot(audioManager.jumpSFX, 2.5f);
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isjumping = true;
        }
        
        if(Input.GetKeyDown(KeyCode.LeftControl) && IsGrounded())
        {
            ctrlCount++;
            if (ctrlCount % 2 == 1)
            {
                animator.SetTrigger("Ctrl");
                var offsetX = gameObject.GetComponent<BoxCollider2D>().offset.x;
                var offsetY = gameObject.GetComponent<BoxCollider2D>().offset.y - 0.1f;
                gameObject.GetComponent<BoxCollider2D>().offset = new Vector2(offsetX, offsetY);
                var x = gameObject.GetComponent<BoxCollider2D>().size.x;
                var y = gameObject.GetComponent<BoxCollider2D>().size.y - 0.25f;
                gameObject.GetComponent<BoxCollider2D>().size = new Vector2(x, y);
            }
            else
            {
                animator.SetTrigger("Ctrl2");
                var offsetX = gameObject.GetComponent<BoxCollider2D>().offset.x;
                var offsetY = gameObject.GetComponent<BoxCollider2D>().offset.y + 0.1f;
                gameObject.GetComponent<BoxCollider2D>().offset = new Vector2(offsetX, offsetY);
                var x = gameObject.GetComponent<BoxCollider2D>().size.x;
                var y = gameObject.GetComponent<BoxCollider2D>().size.y + 0.25f;
                gameObject.GetComponent<BoxCollider2D>().size = new Vector2(x, y);
            }
        }
        
        float vertical = Input.GetAxis("Vertical");
        if (vertical != 0 && ladder)
        {
            rb.velocity = new Vector2(rb.velocity.x, vertical * climbSpeed);
            rb.gravityScale = 0;
            isClimbing = true;
        }
        else 
        {
            rb.gravityScale = 1;
            isClimbing = false;
        }
        
        if (horizontal > 0 && !facingRight)
        {
            Flip();
        }
        else if (horizontal < 0 && facingRight)
        {
            Flip();
        }
        
        if (IsInTheFloor())
        {
            animator.SetBool("Grounded", true);
            animator.SetBool("IsJumping", true);
            Die();
        }

        if (isClimbing)
        {
            if (!audioManager.climbSourceSFX.isPlaying)
            {
                audioManager.climbSourceSFX.volume = 0.7f;
                audioManager.climbSourceSFX.PlayOneShot(audioManager.ladderClimbSFX, 0.7f);
            }
        }
        if (!isClimbing && audioManager.climbSourceSFX.isPlaying)
        {
            audioManager.climbSourceSFX.Stop();
        }
        
        animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        animator.SetBool("Grounded", IsGrounded());
        animator.SetBool("IsJumping", isjumping);
        animator.SetBool("Ladder", isClimbing);
    }

    
    bool IsGrounded()
    {
        if (Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayers) 
            || Physics2D.OverlapCircle(ladderCheck.position, 0.2f, ladderLayers) 
            || Physics2D.OverlapCircle(groundCheck.position, 0.2f, objectLayers))
        {
            isjumping = false;
            return true;
        }

        return false;
    }
    
    bool IsInTheFloor()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, floorLayers);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("ladder"))
        {
            ladder = true;
        }
        if (other.gameObject.CompareTag("coin"))
        {
            audioManager.PlaySFX(audioManager.coinCollectSFX, 0.5f);
            Destroy(other.gameObject);
            scoreManager.AddScore(scoreManager.coinValue);
        }
        if (other.gameObject.CompareTag("spike") || other.gameObject.CompareTag("saw") || other.gameObject.CompareTag("activeLaser") 
            || other.gameObject.CompareTag("acid") || other.gameObject.CompareTag("enemyBullet"))
        {
            Die();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("ladder"))
        {
            ladder = false;
            isClimbing = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("movingPlatform"))
        {
            transform.parent = other.transform;
        }
        
        if (other.gameObject.CompareTag("enemy") || other.gameObject.CompareTag("barrel"))
        {
            Die();
        }
    }
    
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("movingPlatform"))
        {
            transform.parent = null;
        }
    }

    public void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void Die()
    {
        isDying = true;
        speed = 0;
        rb.velocity = new Vector2(0, 0);
        animator.SetBool("IsDying", isDying);
        animator.SetFloat("Speed", 0);
        animator.SetBool("Grounded", true);
        animator.SetBool("IsJumping", true);
        animator.SetBool("Ladder", false);
        StartCoroutine(Wait(1f));
    }
    
    IEnumerator Wait(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        isDying = false;
        animator.SetBool("IsDying", isDying);
        GameObject.Find("GameManager").GetComponent<RespawnManager>().Reset();
    }
}
