using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Tiling : MonoBehaviour
{
    public const int Left = -1;
    public const int Right = 1;
    
    public float offsetX = 5f;
    public bool hasRightBuddy = false;
    public bool hasLeftBuddy = false;
    float width = 0f;
    Camera cam;
    Transform myTransform;
    
    
    void Awake()
    {
        cam = Camera.main;
        myTransform = transform;
    }
    
    
    // Start is called before the first frame update
    void Start()
    {
        width = Mathf.Abs(GetComponent<BoxCollider2D>().size.x * transform.localScale.x);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasLeftBuddy || !hasRightBuddy)
        {
            float camHorizontalExtend = cam.orthographicSize * Screen.width / Screen.height;
            float edgeVisiblePositionRight = (myTransform.position.x + width / 2) - camHorizontalExtend;
            float edgeVisiblePositionLeft = (myTransform.position.x - width / 2) + camHorizontalExtend;

            if (cam.transform.position.x >= edgeVisiblePositionRight - offsetX && !hasRightBuddy)
            {
                SpawnNewBuddy(Right);
                hasRightBuddy = true;
            }
            else if (cam.transform.position.x <= edgeVisiblePositionLeft + offsetX && !hasLeftBuddy)
            {
                SpawnNewBuddy(Left);
                hasLeftBuddy = true;
            }
        }
        
    }
    
    void SpawnNewBuddy(int side)
    {
        Vector3 newPos = new Vector3(myTransform.position.x + width * side, myTransform.position.y, myTransform.position.z);
        Transform newBuddy = Instantiate(myTransform, newPos, myTransform.rotation);
        newBuddy.parent = myTransform.parent;
        Tiling buddyTiling = newBuddy.GetComponent<Tiling>();
        if (side == Left)
        {
            buddyTiling.hasRightBuddy = true;
        }
        else
        {
            buddyTiling.hasLeftBuddy = true;
        }
    }
}
