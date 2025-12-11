using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableLaser : MonoBehaviour
{
    public GameObject laserActive;
    public GameObject laserInactive;
    
    public ButtonMoving buttonMoving;
    
    // Start is called before the first frame update
    void Start()
    {
        laserActive.SetActive(true);
        laserInactive.SetActive(false);
        buttonMoving = GetComponent<ButtonMoving>();
    }

    // Update is called once per frame
    void Update()
    {
        /*if (buttonMoving.buttonPressed)
        {
            laserActive.SetActive(false);
            laserInactive.SetActive(true);
        }
        else
        {
            laserActive.SetActive(true);
            laserInactive.SetActive(false);
        }*/
    }
}
