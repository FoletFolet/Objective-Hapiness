using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;
using static UnityEngine.UI.CanvasScaler;

public class CameraScript : MonoBehaviour
{
    //paramètres initiaux de la caméra
    public int edgeSize;
    public float movementSpeed;
    private Vector3 newPosition;

    private float mousePosX;
    private float mousePosY;

    private void Update()
    {
        //Position de la souris sur l'écran
        mousePosX = Mouse.current.position.x.ReadValue();
        mousePosY = Mouse.current.position.y.ReadValue();

        //Déplace la caméra si la souris est sur le bord de l'écran
        //La vitesse de déplacement est proportionnelle à la distance au boord de la caméra
        if (mousePosX > Screen.width - edgeSize)
        {
            newPosition.x += Math.Min(Math.Abs(mousePosX - (Screen.width - edgeSize)) / edgeSize * movementSpeed, movementSpeed);
        }
        else if (mousePosX < edgeSize)
        {
            newPosition.x -= Math.Min(Math.Abs(mousePosX - edgeSize) / edgeSize * movementSpeed, movementSpeed);
        }

        if (mousePosY > Screen.height - edgeSize)
        {
            newPosition.z += Math.Min(Math.Abs(mousePosY - (Screen.height - edgeSize)) / edgeSize * movementSpeed, movementSpeed);
        }
        else if (mousePosY < edgeSize)
        {
            newPosition.z -= Math.Min(Math.Abs(mousePosY - edgeSize) / edgeSize * movementSpeed, movementSpeed);
        }

        //Déplace la caméra à sa nouvelle position
        transform.position = newPosition;
    }

}
