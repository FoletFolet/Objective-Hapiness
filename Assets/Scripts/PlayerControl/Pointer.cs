using UnityEngine;

public class PointerScript : MonoBehaviour
{
    private InputManager inputManager;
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
        inputManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<InputManager>();
    }

    private void Update()
    {
        Vector3 mousePosition = inputManager.GetMousePos();
        transform.position = mousePosition;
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
