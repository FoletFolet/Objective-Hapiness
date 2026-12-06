using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PointerScript : MonoBehaviour
{
    private InputManager inputManager;
    public GameObject House;
    public GameObject School;
    public GameObject Farm;
    public GameObject Library;
    public GameObject Museum;
    public ToggleGroup toggleGroupBuild;
    public GameObject childBuild;

    void Start()
    {
        inputManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<InputManager>();
    }

    private void Update()
    {
        Vector3 mousePosition = inputManager.GetMousePos();
        transform.position = mousePosition;

        Collider[] colliders = Physics.OverlapSphere(transform.position, 0.1f);
        foreach (Transform child in transform)
        {
            if (child.tag == "Builds")
            {
                SpriteRenderer spriteRenderer = child.GetComponentInChildren<SpriteRenderer>();
                foreach (Collider col in colliders)
                {
                    if (col.gameObject.name == "ConstructibleZone")
                    {
                        spriteRenderer.material.SetColor("_Color", Color.green);

                        if (Input.GetMouseButtonDown(0))
                        {
                            StartCoroutine(placeCheck(child.gameObject));
                        }
                        break;
                    }
                    else spriteRenderer.material.SetColor("_Color", Color.red);
                }

            }
        }
    }

    //Met l'image du pointeur à celle du batiment cliqué
    public void UpdateBuilding(string Buildable)
    {
        foreach (Transform child in transform)
        {
            if (child.tag == "Builds") Destroy(child.gameObject);
        }
        GameObject Build;
        //Crée le batiment correspondant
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
        //Désactive les collisions du batiment
        Build.GetComponent<Collider>().enabled = false;
        Build.GetComponent<NavMeshObstacle>().enabled = false;
        Build.transform.parent = transform;
    }

    public void PlaceBuild(GameObject build)
    {
        //Place le batiment
        build.transform.parent = null;
        build.GetComponent<Construction>().OnPlaced();
        //Réactive les collisions
        build.GetComponent<Collider>().enabled = true;
        build.GetComponent<NavMeshObstacle>().enabled = true;
        //Retire les ressources nécessaires
        BuildableToggleGroup buildableToggleGroup = toggleGroupBuild.GetComponent<BuildableToggleGroup>();
        buildableToggleGroup.setOff();

    }

    private IEnumerator placeCheck(GameObject child)
    {
        yield return new WaitForSeconds(0.3f);
        GameObject.Find("BuildabeToggleGroup").GetComponent<ToggleGroup>().ActiveToggles().FirstOrDefault().isOn = false;
        GameObject.Find("CancelBuild").SetActive(false);
        if (child != null || child.GetComponentInParent<PointerScript>().gameObject.name == "Pointer") PlaceBuild(child.gameObject);
    }
}
