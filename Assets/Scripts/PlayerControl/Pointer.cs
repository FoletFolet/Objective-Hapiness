using UnityEngine;

public class PointerScript : MonoBehaviour
{
    private InputManager inputManager;
    public GameObject House;
    public GameObject School;
    public GameObject Farm;
    public GameObject Library;
    public GameObject Museum;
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
    public void UpdateBuilding(string Buildable)
    {
        GameObject Build;
        switch (Buildable)
        {
            case "House":
                Build = Instantiate(House, transform.position, Quaternion.identity);
                break;
            case "School":
                Build = Instantiate(School, transform.position, Quaternion.identity);
                break;
            case "Farm":
                Build = Instantiate(Farm, transform.position, Quaternion.identity);
                break;
            case "Library":
                Build = Instantiate(Library, transform.position, Quaternion.identity);
                break;
            case "Museum":
                Build = Instantiate(Museum, transform.position, Quaternion.identity);
                break;
            default:
                Build = Instantiate(House, transform.position, Quaternion.identity);
                break;
        }
        Build.transform.parent = transform;
    }
}
