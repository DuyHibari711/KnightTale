using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundControler : MonoBehaviour
{
    private float startPosX, length;
    public GameObject cam;
    public float parallaxEffectX;
    // Start is called before the first frame update
    void Start()
    {
        startPosX = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float distanceX = cam.transform.position.x * parallaxEffectX;
        float movementX = cam.transform.position.x * (1 - parallaxEffectX);

        transform.position = new Vector3(startPosX + distanceX, transform.position.y, transform.position.z);

        if (movementX > startPosX + length)
        {
            startPosX += length;
        }
        else if (movementX < startPosX - length) 
        { 
            startPosX -= length;
        }
    }
}
