using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawner : MonoBehaviour
{
    Vector2 startPos;
    Vector3 startScale;
    Vector3[] childrenStartScales;
    bool originallyActive;
    private RespawnManager respawnManager;
    ScoreManager scoreManager;
    PlayerMovement playerMovement;
    GameObject enemy;
    EnemyMovement enemyMovement;
    
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        originallyActive = gameObject.activeSelf;
        respawnManager = GameObject.Find("GameManager").GetComponent<RespawnManager>();
        respawnManager.AddRespawner(this);
        
        startScale = transform.localScale;
        childrenStartScales = new Vector3[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            childrenStartScales[i] = transform.GetChild(i).localScale;
        }
        
        scoreManager = GameObject.Find("GameManager").GetComponent<ScoreManager>();
        
        playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        enemy = GameObject.FindWithTag("enemy");
        if (enemy != null)
        {
            enemyMovement = enemy.GetComponent<EnemyMovement>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void Respawn()
    {
        transform.position = startPos;
        gameObject.SetActive(originallyActive);
        playerMovement.speed = 5.0f;
        if (enemyMovement != null)
        {
            enemyMovement.speed = 1.5f;
            if (enemyMovement.gameObject.transform.rotation.y != 0 || enemyMovement.gameObject.transform.localScale.x < 0)
            {
                enemyMovement.Flip();
                enemyMovement.isFacingRight = true;
            }
        }
        
        if (playerMovement.gameObject.transform.rotation.y != 0 || playerMovement.gameObject.transform.localScale.x < 0)
        {
            playerMovement.Flip();
            playerMovement.facingRight = true;
        }
        
        transform.localScale = startScale;
        
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).localScale = childrenStartScales[i];
        }
    }
}
