using System;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public int edgeSize;
    public float movementSpeed;
    private Vector3 newPosition;
    public float movementSensitivity;
    private void Awake()
    {
        
    }

    private void Update()
    {
        Debug.Log("aaa");
        if (Input.mousePosition.x > Screen.width - edgeSize)
        {
            newPosition.x += movementSpeed;
        }
        else if (Input.mousePosition.x < edgeSize)
        {
            newPosition.x -= movementSpeed;
        }
        else if (Input.mousePosition.y > Screen.height - edgeSize)
        {
            newPosition.y += movementSpeed;
        }
        else if (Input.mousePosition.y < edgeSize)
        {
            newPosition.y -=  movementSpeed;
        }
        transform.position = Vector3.Lerp(transform.position, newPosition, Time.deltaTime * movementSensitivity);
    }

}
