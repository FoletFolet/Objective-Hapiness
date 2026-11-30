using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;
using static UnityEngine.UI.CanvasScaler;

public class CameraScript : MonoBehaviour
{
    private int edgeSize;
    public float movementSpeed;
    private Vector3 newPosition;

    private float mousePosX;
    private float mousePosY;

    private void Awake()
    {
        edgeSize = Screen.width / 10;
    }

    private void Update()
    {
        mousePosX = Mouse.current.position.x.ReadValue();
        mousePosY = Mouse.current.position.y.ReadValue();

        Debug.Log(mousePosX + " / " + (Screen.width - edgeSize));
        if (mousePosX > Screen.width - edgeSize)
        {
            newPosition.x += Math.Abs(mousePosX - (Screen.width - edgeSize))/edgeSize * movementSpeed;
        }
        else if (mousePosX < edgeSize)
        {
            newPosition.x -= Math.Abs(mousePosX - edgeSize) / edgeSize * movementSpeed;
        }

        if (mousePosY > Screen.height - edgeSize)
        {
            newPosition.z += Math.Abs(mousePosY - (Screen.height - edgeSize)) / edgeSize * movementSpeed;
        }
        else if (mousePosY < edgeSize)
        {
            newPosition.z -= Math.Abs(mousePosY - edgeSize) / edgeSize * movementSpeed;
        }
        //transform.position = Vector3.Lerp(transform.position, newPosition, Time.deltaTime);
        transform.position = newPosition;
    }

}
