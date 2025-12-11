using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMoving : MonoBehaviour
{
    
    public Transform player;
    public float smoothSpeed = 0.4f;
    public Vector3 offset;
    
    public Transform lowerEndpoint;
    public Transform upperEndpoint;
    public Transform endpoint;
    
    private float orthoVerticalSize;
    private float orthoHorizontalSize;
    
    // Start is called before the first frame update
    void Start()
    {
        offset = player.position - transform.position;
        orthoVerticalSize = Camera.main.orthographicSize;
        orthoHorizontalSize = orthoVerticalSize * Camera.main.aspect;
        lowerEndpoint = GameObject.Find("Point").GetComponent<Transform>();
        //upperEndpoint = GameObject.Find("PointUpper").GetComponent<Transform>();
        //endpoint = GameObject.Find("Endpoint").GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        endpoint = GameObject.Find("Endpoint").GetComponent<Transform>();
        
        Vector3 desiredPosition = player.position - offset;
        
        if (desiredPosition.x > endpoint.position.x - orthoHorizontalSize)
        {
            desiredPosition.x = endpoint.position.x - orthoHorizontalSize;
        }
        
        if (desiredPosition.y < lowerEndpoint.position.y + orthoVerticalSize)
        {
            desiredPosition.y = lowerEndpoint.position.y + orthoVerticalSize;
        }
        else if (desiredPosition.y > upperEndpoint.position.y - orthoVerticalSize)
        {
            desiredPosition.y = upperEndpoint.position.y - orthoVerticalSize;
        }
        
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
