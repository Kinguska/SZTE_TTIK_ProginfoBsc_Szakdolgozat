using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootingWithCursor : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 mousePos;
    public GameObject firePrefab;
    public GameObject bigFirePrefab;
    public Transform fireSpawnPoint;
    
    public bool canFire = true;
    public bool canBigFire = true;
    public float bulletSpeed = 10f;
    public float timer = 0f;
    public float bigFireTimer = 0f;
    private float nextFireTime = 0.5f;
    private float nextBigFireTime = 10f;
    
    private Rigidbody2D rb;
    Vector3 direction;
    
    PlayerMovement playerMovement;
    
    GameObject fire;
    
    AudioManager audioManager;
    
    // Start is called before the first frame update
    void Start()
    {
        //mainCamera = GameObject.Find("MainCamera").GetComponent<Camera>();
        mainCamera = Camera.main;
        fireSpawnPoint = GameObject.Find("FireTransform").GetComponent<Transform>();
        firePrefab = GameObject.Find("blastPrefab");
        bigFirePrefab = GameObject.Find("blastPrefabBig");
        rb = firePrefab.GetComponent<Rigidbody2D>();
        
        direction = mousePos - transform.position;
        playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        
        direction = mousePos - transform.position;
        
        if (!playerMovement.facingRight)
        {
            direction.x = -direction.x;
            direction.y = -direction.y;
        }
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        if (!canFire)
        {
            timer += Time.deltaTime;
            if (timer >= nextFireTime)
            {
                canFire = true;
                timer = 0f;
            }
        }
        
        if (!canBigFire)
        {
            bigFireTimer += Time.deltaTime; 
            if (bigFireTimer >= nextBigFireTime)
            {
                canBigFire = true;
                bigFireTimer = 0f;
            }
        }
        
        if (Input.GetMouseButton(0) && canFire && Time.timeScale != 0)
        {
            canFire = false;
            audioManager.PlaySFX(audioManager.shootSFX, 0.6f);
            
            if (playerMovement.facingRight)
            {
                fire = Instantiate(firePrefab, fireSpawnPoint.position, transform.rotation*Quaternion.Euler(0, 0, 180));
            }
            else
            {
                fire = Instantiate(firePrefab, fireSpawnPoint.position, transform.rotation*Quaternion.Euler(0, 0, 0));
            }
            
            if (!playerMovement.facingRight)
            {
                fire.GetComponent<Rigidbody2D>().velocity = new Vector2(-direction.x, -direction.y).normalized * bulletSpeed;
            }
            else
            {
                fire.GetComponent<Rigidbody2D>().velocity = new Vector2(direction.x, direction.y).normalized * bulletSpeed;
            }
            Destroy(fire, 2f);
        }
        
        if (Input.GetMouseButton(1) && canBigFire && Time.timeScale != 0)
        {
            audioManager.PlaySFX(audioManager.shootBigSFX, 0.6f);
            
            canBigFire = false;
            
            if (playerMovement.facingRight)
            {
                fire = Instantiate(bigFirePrefab, fireSpawnPoint.position, transform.rotation*Quaternion.Euler(0, 0, 180));
            }
            else
            {
                fire = Instantiate(bigFirePrefab, fireSpawnPoint.position, transform.rotation*Quaternion.Euler(0, 0, 0));
            }
            
            if (!playerMovement.facingRight)
            {
                fire.GetComponent<Rigidbody2D>().velocity = new Vector2(-direction.x, -direction.y).normalized * bulletSpeed;
            }
            else
            {
                fire.GetComponent<Rigidbody2D>().velocity = new Vector2(direction.x, direction.y).normalized * bulletSpeed;
            }
            Destroy(fire, 2f);
        }
        else if (Input.GetMouseButton(1) && !canBigFire)
        {
            if (!audioManager.noBigAmmoSourceSFX.isPlaying)
            {
                audioManager.noBigAmmoSourceSFX.PlayOneShot(audioManager.shootNoBigAmmoSFX, 0.6f);
            }
        }
    }
    
    public void DestroyFire()
    {
        Destroy(fire);
    }
}
