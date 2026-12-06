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
    public Camera cam;
    private CameraZoom camZoom;
    [SerializeField] private float speedmult;

    private void Awake()
    {
        camZoom = cam.GetComponent<CameraZoom>();
    }

    private void Update()
    {
        //Position de la souris sur l'écran
        mousePosX = Mouse.current.position.x.ReadValue();
        mousePosY = Mouse.current.position.y.ReadValue();
        movementSpeed = camZoom.zoom * speedmult;


        //Déplace la caméra si la souris est sur le bord de l'écran
        //La vitesse de déplacement est proportionnelle à la distance au boord de la caméra
        if (mousePosX > Screen.width - edgeSize)
        {
            newPosition.x = Math.Min(75, transform.position.x + Math.Min(Math.Abs(mousePosX - (Screen.width - edgeSize)) / edgeSize * movementSpeed, movementSpeed) * Time.deltaTime);
        }
        else if (mousePosX < edgeSize)
        {
            newPosition.x = Math.Max(-60,transform.position.x - Math.Min(Math.Abs(mousePosX - edgeSize) / edgeSize * movementSpeed, movementSpeed) * Time.deltaTime);
        }

        if (mousePosY > Screen.height - edgeSize)
        {
            newPosition.z = Math.Min(75,transform.position.z + Math.Min(Math.Abs(mousePosY - (Screen.height - edgeSize)) / edgeSize * movementSpeed, movementSpeed) * Time.deltaTime);
        }
        else if (mousePosY < edgeSize)
        {
            newPosition.z = Math.Max(-115,transform.position.z - Math.Min(Math.Abs(mousePosY - edgeSize) / edgeSize * movementSpeed, movementSpeed) * Time.deltaTime);
        }

        //Déplace la caméra à sa nouvelle position
        transform.position = newPosition;
    }

}
