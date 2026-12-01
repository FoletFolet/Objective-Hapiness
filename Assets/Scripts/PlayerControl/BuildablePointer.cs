using System.Diagnostics;
using UnityEngine;

public class BuildablePointer : MonoBehaviour
{
    private GameObject Pointer;
    public SpriteRenderer image;
    public Sprite House;
    public Sprite School;
    public Sprite Farm;
    public Sprite Library;
    public Sprite Museum;
    public bool isActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Pointer = GetComponent<GameObject>();
    }

    private void Update()
    {
        if (isActive)
        {
            //
        }
    }

    //Met l'image du pointeur à celle du batiment cliqué
    public void UpdateImage(string Buildable)
    {
        switch (Buildable)
        {
            case "House":
                image.sprite = House;
                break;
            case "School":
                image.sprite = School;
                break;
            case "Farm":
                image.sprite = Farm;
                break;
            case "Library":
                image.sprite = Library;
                break;
            case "Museum":
                image.sprite = Museum;
                break;
        }
    }
}
