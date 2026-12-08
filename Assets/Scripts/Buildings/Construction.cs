using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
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
    private GameObject smoke;

    BuildableToggleGroup buildableToggleGroup;

    [SerializeField] private int prosperityBuild;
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

        smoke = transform.Find("Smoke").gameObject;
        smoke.SetActive(false);
        buildableToggleGroup = GameObject.Find("BuildabeToggleGroup").GetComponent<BuildableToggleGroup>();
    }
    // Update is called once per frame
    void Update()
    {
        //Si pas assez de lapins actuellement en train de travailler / sur la route
        if (workingBunnies.Count < neededBunnies)
        {
            List<GameObject> availableBunnies = GameObject.FindGameObjectsWithTag("Bunny").Where(bunny => bunny.GetComponent<BunnyScript>().job.ToString() == "Macon" && !bunny.GetComponent<BunnyScript>().isTired && !bunny.GetComponent<BunnyScript>().isStudying && !bunny.GetComponent<BunnyScript>().isWorking).ToList();

            //Trie la liste en fonction de la distance avec le batiment
            availableBunnies = availableBunnies.OrderBy(bunny => (bunny.transform.position - transform.position).sqrMagnitude).ToList();

            for (int i = 0; i < availableBunnies.Count; i++)
            {
                //Arrête le for si on a assez de Lapins
                if (workingBunnies.Count >= neededBunnies) break;
                GameObject bunny = availableBunnies[i];
                BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
                PlayerController playerController = bunny.GetComponent<PlayerController>();
                workingBunnies.Add(bunny);
                bunnyScript.isWorking = true;
                playerController.bunnyTarget = gameObject;
                playerController.targetType = "Construction";
                playerController.MoveToTarget();
            }
        }
        //Si assez de macons travaillent, on incrémente le minuteur
        if (workingBunnies.Count == neededBunnies && workersNear() && chrono < constructionTime && !built && !BoucleGameplay.isPaused) chrono += Time.deltaTime * BoucleGameplay.speedMult;

        //Quand le temps est écoulé
        if (chrono >= constructionTime) ConstructionFinished();
    }

    //Renvoie true si tout les lapins sont proche de leur cible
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
        spriteRenderer.sprite = null;
        spriteRenderer.material.SetColor("_Color", Color.white);
        //Désactive les autres scripts du batiment
        MonoBehaviour[] scripts = gameObject.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            if (script.GetType().Name == "Construction")
            {
                script.enabled = true;
                //Retire les ressources nécessaires
                buildableToggleGroup.setOff();
                continue;
            }
            script.enabled = false;
        }
        smoke.SetActive(true);
    }

    public void ConstructionFinished()
    {
        built = true;
        //Donne de la prosperité
        Ressources.addProsperity(prosperityBuild);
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
        //Les lapins ont de nouveau leurs collisions et peuvent de nouveau retravailler
        foreach ( GameObject bunny in workingBunnies)
        {
            bunny.GetComponent<Collider>().enabled = true;
            bunny.GetComponent<NavMeshAgent>().enabled = true;
            bunny.GetComponent<BunnyScript>().isWorking = false;
            bunny.GetComponent<BunnyWander>().enabled = true;
        }
        smoke.SetActive(false);

    }
}
