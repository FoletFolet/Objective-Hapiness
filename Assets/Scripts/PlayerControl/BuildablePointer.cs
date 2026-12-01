using System.Diagnostics;
using UnityEngine;

public class BuildablePointer : MonoBehaviour
{
    private GameObject Pointer;
    public Sprite House;
    public Sprite School;
    public Sprite Farm;
    public Sprite Library;
    public Sprite Museum;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Pointer = GetComponent<GameObject>();
    }

    // Update is called once per frame
    public void UpdateImage(string Buildable)
    {
        switch (Buildable)
        {
            case "House":
                break;
        }
    }
}
