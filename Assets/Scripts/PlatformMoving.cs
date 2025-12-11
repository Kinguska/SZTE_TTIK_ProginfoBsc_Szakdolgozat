using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformMoving : MonoBehaviour
{
    float speed = 2.0f;
    float timeSpendIdle = 0.0f;
    public GameObject movingPlatform;
    private GameObject[] levers;
    GameObject nearestLever;
    
    bool right = true;
    
    public GameObject point1;
    public GameObject point2;
    private Transform target;
    
    GameObject[] leftPoints;
    GameObject[] rightPoints;
    GameObject nearestLeftPoint;
    GameObject nearestRightPoint;
    
    private MoveLever moveLever;
    
    AudioManager audioManager;
    bool isPlayerNear = false;
    AudioSource platformAudioSource;
    
    // Start is called before the first frame update
    void Start()
    {
        leftPoints = GameObject.FindGameObjectsWithTag("movingPlatformPointLeft");
        rightPoints = GameObject.FindGameObjectsWithTag("movingPlatformPointRight");
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();

        foreach (var leftPoint in leftPoints)
        {
            if (nearestLeftPoint == null)
            {
                nearestLeftPoint = leftPoint;
            }
            else if (Vector2.Distance(transform.position, leftPoint.transform.position) < Vector2.Distance(transform.position, nearestLeftPoint.transform.position))
            {
                nearestLeftPoint = leftPoint;
            }
        }
        
        foreach (var rightPoint in rightPoints)
        {
            if (nearestRightPoint == null)
            {
                nearestRightPoint = rightPoint;
            }
            else if (Vector2.Distance(transform.position, rightPoint.transform.position) < Vector2.Distance(transform.position, nearestRightPoint.transform.position))
            {
                nearestRightPoint = rightPoint;
            }
        }
        
        point1 = nearestLeftPoint;
        point2 = nearestRightPoint;
        
        target = point2.transform;
        
        movingPlatform = this.gameObject;
        levers = GameObject.FindGameObjectsWithTag("lever");
        foreach (var lever in levers)
        {
            if (nearestLever == null)
            {
                nearestLever = lever;
            }
            else if (Vector2.Distance(transform.position, lever.transform.position) < Vector2.Distance(transform.position, nearestLever.transform.position))
            {
                nearestLever = lever;
            }
        }
        
        moveLever = nearestLever.GetComponent<MoveLever>();
        platformAudioSource = movingPlatform.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!moveLever.LeverMoved())
        {
            return;
        }
        
        isPlayerNear = false;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float distance = Vector2.Distance(movingPlatform.transform.position, player.transform.position);
            if (distance < 20.0f)
            {
                isPlayerNear = true;
            }
        }
        
        platformAudioSource = movingPlatform.GetComponent<AudioSource>();
        
        if (target == point2.transform)
        {
            transform.position = Vector3.MoveTowards(transform.position, point2.transform.position, speed * Time.deltaTime);
            if (!platformAudioSource.isPlaying && Vector2.Distance(movingPlatform.transform.position, point2.transform.position) >= 0.1f && isPlayerNear)
            {
                platformAudioSource.volume = 0.9f;
                platformAudioSource.PlayOneShot(audioManager.platformMoveSFX, 0.9f);
            }
        }
        else if (target == point1.transform)
        {
            transform.position = Vector3.MoveTowards(transform.position, point1.transform.position, speed * Time.deltaTime);
            if (!platformAudioSource.isPlaying && Vector2.Distance(movingPlatform.transform.position, point1.transform.position) >= 0.1f && isPlayerNear)
            {
                platformAudioSource.volume = 0.9f;
                platformAudioSource.PlayOneShot(audioManager.platformMoveSFX, 0.9f);
            }
        }
        
        if (Vector2.Distance(movingPlatform.transform.position, point1.transform.position) < 0.1f && target == point1.transform)
        { 
            platformAudioSource.Stop();
            transform.position = point1.transform.position;
            timeSpendIdle += Time.deltaTime;
            if (timeSpendIdle > 2.0f)
            {
                target = point2.transform;
                timeSpendIdle = 0.0f;
            }
        }
        else if (Vector2.Distance(movingPlatform.transform.position, point2.transform.position) < 0.1f && target == point2.transform)
        {
            platformAudioSource.Stop();
            transform.position = point2.transform.position;
            timeSpendIdle += Time.deltaTime;
            if (timeSpendIdle > 2.0f)
            {
                target = point1.transform;
                timeSpendIdle = 0.0f;
            }
        }
    }
}
