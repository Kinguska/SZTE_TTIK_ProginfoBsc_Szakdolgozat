using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGenerator : MonoBehaviour
{
    
    public GameObject[] levelPrefabs;
    public float[] levelPrefabsDistanceToTopPoint;
    public float[] levelPrefabsDistanceToBottomPoint;
    
    
    public GameObject startPart;
    public GameObject endPart;
    public GameObject Point;
    public GameObject PointUpper;
    public GameObject AcidPoint;

    public GameObject tileTopPoint;
    public GameObject tileBottomPoint;
    
    public TileHeight tileHeight;
    
    float distanceBetweenEndPointAndPointUpper = Mathf.Infinity;
    float distanceBetweenEndPointAndAcidPoint = Mathf.Infinity;
    
    private int i;

    private Vector3 endPoint;
    
    int levelPartCount = 12;
    
    void Awake()
    {
        
    }

    // Start is called before the first frame update
    void Start()
    {
        
        Point = GameObject.Find("Point");
        PointUpper = GameObject.Find("PointUpper");
        AcidPoint = GameObject.Find("AcidPoint");

        switch (SceneManager.GetActiveScene())
        {
            case { buildIndex: 2 }:
                levelPartCount = 12;
                //levelPartCount = 1;
                break;
            case { buildIndex: 3 }:
                levelPartCount = 16;
                //levelPartCount = 1;
                break;
            case { buildIndex: 4 }:
                levelPartCount = 20;
                //levelPartCount = 1;
                break;
            case { buildIndex: 5 }:
                levelPartCount = 24;
                //levelPartCount = 1;
                break;
            case { buildIndex: 6 }:
                levelPartCount = 28;    
                //levelPartCount = 1;
                break;
        }
        
        GameObject lastLevelPart;
        endPoint = startPart.gameObject.transform.Find("TileEndpoint").position;
        
        endPoint.x += 3f;
        endPoint.y = Random.Range(-2f, 0.3f);
        
        distanceBetweenEndPointAndPointUpper = PointUpper.transform.position.y - endPoint.y;
        distanceBetweenEndPointAndAcidPoint = endPoint.y - AcidPoint.transform.position.y;
        lastLevelPart = GenerateLevel(endPoint);
        
        for (i = 0; i < levelPartCount; i++)
        {
            endPoint = lastLevelPart.gameObject.transform.Find("TileEndpoint").position;
            endPoint.x += 3f;
            if (lastLevelPart.transform.position.y + 1f < PointUpper.transform.position.y 
                || lastLevelPart.transform.position.y - 3f > AcidPoint.transform.position.y)
            {
                endPoint.y += Random.Range(-2f, 0.3f);
            }
            else if (lastLevelPart.transform.position.y - 3f < AcidPoint.transform.position.y)
            {
                endPoint.y += Random.Range(0, 0.3f);
            }
            else if (lastLevelPart.transform.position.y + 1f > PointUpper.transform.position.y)
            {
                endPoint.y += Random.Range(-2f, 0f);
            }
            else
            {
                endPoint.y = lastLevelPart.transform.position.y;
            }
            
            distanceBetweenEndPointAndPointUpper = PointUpper.transform.position.y - endPoint.y;
            distanceBetweenEndPointAndAcidPoint = endPoint.y - AcidPoint.transform.position.y;
            
            lastLevelPart = GenerateLevel(endPoint);
        }
        endPoint = lastLevelPart.gameObject.transform.Find("TileEndpoint").position;
        endPoint.x += 3f;
        
        distanceBetweenEndPointAndPointUpper = PointUpper.transform.position.y - endPoint.y;
        if (distanceBetweenEndPointAndPointUpper < 6.5f)
        {
            endPoint.y -= 6.5f - distanceBetweenEndPointAndPointUpper;
        }
        Instantiate(endPart, endPoint, Quaternion.identity);
        
    }
    
    private GameObject GenerateLevel(Vector3 endPointToGenerate)
    {
        int randomIndex = Random.Range(0, levelPrefabs.Length);
        GameObject selectedLevelPrefab;
        
        if (i == 0)
        {
            GameObject[] temp = new GameObject[levelPrefabs.Length];
            
            int index = 0;
            for (int j = 0; j < levelPrefabs.Length; j++)
            {
                if (!levelPrefabs[j].name.ToLower().Contains("enemy"))
                {
                    temp[index] = levelPrefabs[j];
                    index++;
                }
            }
            GameObject[] levelPrefabNewLevelFirstPart = new GameObject[index];
            for (int k = 0; k < index; k++)
            {
                levelPrefabNewLevelFirstPart[k] = temp[k];
            }
            randomIndex = Random.Range(0, levelPrefabNewLevelFirstPart.Length);
            selectedLevelPrefab = levelPrefabNewLevelFirstPart[randomIndex];
            endPoint = endPointToGenerate;
            
            selectedLevelPrefab = CheckIfLevelPartIsInHeightRange(selectedLevelPrefab, randomIndex, levelPrefabNewLevelFirstPart, endPoint);
            endPointToGenerate = endPoint;
        }
        else
        {
            selectedLevelPrefab = levelPrefabs[randomIndex];
            endPoint = endPointToGenerate;
            
            selectedLevelPrefab = CheckIfLevelPartIsInHeightRange(selectedLevelPrefab, randomIndex, levelPrefabs, endPoint);
            endPointToGenerate = endPoint;
        }
        
        GameObject levelPart = Instantiate(selectedLevelPrefab, endPointToGenerate, Quaternion.identity);
        return levelPart;
    }
    
    public GameObject CheckIfLevelPartIsInHeightRange(GameObject levelPartToCheck, int index, GameObject[] levelPrefabsFromCheck, Vector3 endPointToCheck)
    {
        float heightFromTileToTopPoint = levelPrefabsDistanceToTopPoint[index];
        float heightFromTileToBottomPoint = levelPrefabsDistanceToBottomPoint[index];
        
        if (distanceBetweenEndPointAndPointUpper <= heightFromTileToTopPoint + 4f)
        {
            int randomIndex = Random.Range(0, levelPrefabsFromCheck.Length);
            levelPartToCheck = levelPrefabsFromCheck[randomIndex];
            index = randomIndex;
            endPointToCheck.y -= 0.2f;
            endPoint.y -= 0.2f;
            distanceBetweenEndPointAndPointUpper = PointUpper.transform.position.y - endPointToCheck.y;
            CheckIfLevelPartIsInHeightRange(levelPartToCheck, index, levelPrefabsFromCheck, endPointToCheck);
        }
        else if (distanceBetweenEndPointAndAcidPoint <= heightFromTileToBottomPoint + 2f)
        {
            int randomIndex = Random.Range(0, levelPrefabsFromCheck.Length);
            levelPartToCheck = levelPrefabsFromCheck[randomIndex];
            index = randomIndex;
            endPointToCheck.y += 0.01f;
            endPoint.y += 0.01f;
            distanceBetweenEndPointAndAcidPoint = endPointToCheck.y - AcidPoint.transform.position.y;
            CheckIfLevelPartIsInHeightRange(levelPartToCheck, index, levelPrefabsFromCheck, endPointToCheck);
        }
        
        return levelPartToCheck;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
