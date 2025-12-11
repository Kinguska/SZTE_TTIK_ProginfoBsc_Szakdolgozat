using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine;

//not ready!!
public class EnemyShooting : MonoBehaviour
{
    public GameObject firePrefab;
    public Transform fireSpawnPoint1;
    public Transform fireSpawnPoint2;
    public Transform fireSpawnPoint;
    
    private Rigidbody2D rb;
    Vector3 playerPos;
    Vector3 direction;
    Camera mainCamera;
    
    public bool canFire = true;
    public float fireSpeed = 5f;
    public float timer = 0f;
    private float nextFireTime = 1.5f;
    public bool dying = false;
    
    public GameObject enemy;
    public EnemyMovement enemyMovement;
    
    AudioManager audioManager;
    
    // Start is called before the first frame update
    void Start()
    {
        //fireSpawnPoint1 = GameObject.Find("ShootTransform").GetComponent<Transform>();
        //fireSpawnPoint2 = GameObject.Find("ShootTransform2").GetComponent<Transform>();
        firePrefab = GameObject.Find("enemyBlastPrefab");
        rb = firePrefab.GetComponent<Rigidbody2D>();
        enemyMovement = enemy.GetComponent<EnemyMovement>();
        direction = playerPos - transform.position;
        mainCamera = Camera.main;
        
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        enemyMovement = enemy.GetComponent<EnemyMovement>(); 
        playerPos = GameObject.Find("Player").transform.position;
        direction = playerPos - transform.position;
        
        if (enemyMovement.isFacingRight 
            && Vector2.Distance(playerPos, fireSpawnPoint1.position) < Vector2.Distance(playerPos, fireSpawnPoint2.position)
            || !enemyMovement.isFacingRight 
            && Vector2.Distance(playerPos, fireSpawnPoint1.position) < Vector2.Distance(playerPos, fireSpawnPoint2.position))
        {
            fireSpawnPoint = fireSpawnPoint1;
        }
        else if (enemyMovement.isFacingRight 
                 && Vector2.Distance(playerPos, fireSpawnPoint1.position) > Vector2.Distance(playerPos, fireSpawnPoint2.position)
                 || !enemyMovement.isFacingRight 
                 && Vector2.Distance(playerPos, fireSpawnPoint1.position) > Vector2.Distance(playerPos, fireSpawnPoint2.position))
        {
            fireSpawnPoint = fireSpawnPoint2;
        }
        
        if (!enemyMovement.isFacingRight)
        {
            direction.x = -direction.x;
            direction.y = -direction.y;
        }
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        
        if (!canFire && !dying)
        {
            timer += Time.deltaTime;
            if (timer >= nextFireTime)
            {
                canFire = true;
                timer = 0f;
            }
        }
        
        if (canFire && !dying && Vector2.Distance(transform.position, playerPos) < 10f && Vector2.Distance(transform.position, playerPos) > 1f)
        {
            canFire = false;
            GameObject fire;
            audioManager.PlaySFX(audioManager.enemyShootSFX, 0.8f);
            
            if (enemyMovement.isFacingRight)
            {
                fire = Instantiate(firePrefab, fireSpawnPoint.position, transform.rotation*Quaternion.Euler(0, 0, 0));
                canFire = false;
            }
            else
            {
                fire = Instantiate(firePrefab, fireSpawnPoint.position, transform.rotation*Quaternion.Euler(0, 0, 180));
                canFire = false;
            }
            if (!enemyMovement.isFacingRight)
            {
                fire.GetComponent<Rigidbody2D>().velocity = new Vector2(-direction.x, -direction.y).normalized * fireSpeed;
            }
            else
            {
                fire.GetComponent<Rigidbody2D>().velocity = new Vector2(direction.x, direction.y).normalized * fireSpeed;
            }
            Destroy(fire, 1.5f);
        }
    }

    public void Dying()
    {
        dying = true;
        canFire = false;
        if (GameObject.FindGameObjectsWithTag("enemyBullet").Length > 0)
        {
            foreach (var bullet in GameObject.FindGameObjectsWithTag("enemyBullet"))
            {
                if (bullet.name == "enemyBlastPrefab")
                {
                    continue;
                }
                Destroy(bullet);
            }
        }
    }
}
