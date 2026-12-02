using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Construction : MonoBehaviour
{
    public enum Buildings
    {
        House,
        School,
        Farm,
        Library,
        Museum
    }
    public Buildings building;
    private SpriteRenderer spriteRenderer;
    public Sprite construction;
    public Sprite BaseImage;
    public int constructionTime;
    public float chrono;
    public bool built;
    public List<GameObject> workingBunnies;
    public int neededBunnies;
    private ToggleGroup toggleGroup;

    private void Awake()
    {
        toggleGroup = GameObject.Find("BuildabeToggleGroup").GetComponent<ToggleGroup>();
        chrono = 0;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        GameObject build;
        switch (building)
        {
            case Buildings.House:
                build = GameObject.Find("House_Icon");
                break;
            case Buildings.School:
                build = GameObject.Find("School_Icon");
                break;
            case Buildings.Farm:
                build = GameObject.Find("Farm_Icon");
                break;
            case Buildings.Library:
                build = GameObject.Find("Library_Icon");
                break;
            case Buildings.Museum:
                build = GameObject.Find("Museum_Icon");
                break;
            default:
                build = GameObject.Find("House_Icon");
                break;
        }
        neededBunnies = build.GetComponent<BuildableToggle>().macons;
    }
    // Update is called once per frame
    void Update()
    {
        //Si pas assez de lapins actuellement en train de travailler / sur la route
        if (workingBunnies.Count < neededBunnies)
        {
            List<GameObject> availableBunnies = new List<GameObject>();
            foreach (GameObject bunny in GameObject.FindGameObjectsWithTag("Bunny"))
            {
                BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
                Debug.Log(!bunnyScript.isWorking && bunnyScript.job.ToString() == "Macon" && !bunnyScript.isTired);
                if (!bunnyScript.isWorking && bunnyScript.job.ToString() == "Macon" && !bunnyScript.isTired)
                {
                    workingBunnies.Add(bunny);
                    bunnyScript.isWorking = true;
                    bunny.GetComponent<PlayerController>().bunnyTarget = gameObject;
                    bunny.GetComponent<PlayerController>().targetType = "Building";
                    bunny.GetComponent<PlayerController>().MoveToTarget();
                }
            }
        }
        //Si assez de macons travaillent, on incrémente le minuteur
        if (workingBunnies.Count == neededBunnies && workersNear() && chrono < constructionTime && !built) chrono += Time.deltaTime * BoucleGameplay.speedMult;

        //Quand le temps est écoulé
        if (chrono >= constructionTime) ConstructionFinished();
    }

    public bool workersNear()
    {
        foreach (GameObject bunny in workingBunnies)
        {
            NavMeshAgent agent = bunny.GetComponent<NavMeshAgent>();
            if (!agent.enabled || agent == null) continue;
            if (agent.pathPending) return false;
            if (agent.remainingDistance > agent.stoppingDistance) return false;
        }
        return true;
    }

    public void OnPlaced()
    {
        spriteRenderer.sprite = construction;
        //Désactive les autres scripts du batiment
        MonoBehaviour[] scripts = gameObject.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            if (script.GetType().Name == "Construction")
            {
                script.enabled = true;
                continue;
            }
            script.enabled = false;
        }
    }

    public void ConstructionFinished()
    {
        built = true;
        spriteRenderer.sprite = BaseImage;
        //Active les autres scripts du batiment
        MonoBehaviour[] scripts = gameObject.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            if (script.GetType().Name == "Construction")
            {
                script.enabled = false;
                continue;
            }
            script.enabled = true;
        }

    }
}
