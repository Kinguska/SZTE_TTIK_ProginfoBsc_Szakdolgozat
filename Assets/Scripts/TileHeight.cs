using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileHeight : MonoBehaviour
{
    public GameObject tile;
    /*
    public GameObject[] tileTopPoints;
    public GameObject[] tileBottomPoints;
    
    public GameObject nearestTopPoint;
    public GameObject nearestBottomPoint;
    */
    public GameObject tileTopPoint;
    public GameObject tileBottomPoint;
    
    public float heightFromTileToTopPoint;
    public float heightFromTileToBottomPoint;
    
    public float tileHeight;
    
    // Start is called before the first frame update
    void Start()
    {
        tile = this.gameObject;
        
        tileTopPoint = tile.transform.Find("topPoint").gameObject;
        tileBottomPoint = tile.transform.Find("bottomPoint").gameObject;
        
        //heightFromTileToTopPoint = Vector2.Distance(tile.transform.position, tileTopPoint.transform.position);
        //heightFromTileToBottomPoint = Vector2.Distance(tile.transform.position, tileBottomPoint.transform.position);
        
        heightFromTileToTopPoint = tileTopPoint.transform.position.y - tile.transform.position.y;
        heightFromTileToBottomPoint = tile.transform.position.y - tileBottomPoint.transform.position.y;
        
        
        /*tileTopPoints = GameObject.FindGameObjectsWithTag("tileTopPoint");
        tileBottomPoints = GameObject.FindGameObjectsWithTag("tileBottomPoint");
        
        foreach (GameObject topPoint in tileTopPoints)
        {
            if (nearestTopPoint == null)
            {
                nearestTopPoint = topPoint;
            }
            else if (Vector2.Distance(tile.transform.position, topPoint.transform.position) < Vector2.Distance(tile.transform.position, nearestTopPoint.transform.position))
            {
                nearestTopPoint = topPoint;
            }
        }
        
        foreach (GameObject bottomPoint in tileBottomPoints)
        {
            if (nearestBottomPoint == null)
            {
                nearestBottomPoint = bottomPoint;
            }
            else if (Vector2.Distance(tile.transform.position, bottomPoint.transform.position) < Vector2.Distance(tile.transform.position, nearestBottomPoint.transform.position))
            {
                nearestBottomPoint = bottomPoint;
            }
        }*/
        
        //tileHeight = (nearestTopPoint.transform.position.y + nearestBottomPoint.transform.position.y) / 2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public GameObject GetTopPoint()
    {
        return tileTopPoint;
    }
    
    public GameObject GetBottomPoint()
    {
        return tileBottomPoint;
    }
    
    public float GetHeightFromTileToTopPoint()
    {
        return heightFromTileToTopPoint;
    }
    
    public float GetHeightFromTileToBottomPoint()
    {
        return heightFromTileToBottomPoint;
    }
}
