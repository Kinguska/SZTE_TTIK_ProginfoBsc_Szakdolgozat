using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public List<Respawner> respawners;

    private void Awake()
    {
        respawners = new List<Respawner>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Reset()
    {
        foreach (Respawner respawner in respawners)
        {
            respawner.Respawn();
        }
    }
    
    public void AddRespawner(Respawner respawner)
    {
        respawners.Add(respawner);
    }
}
