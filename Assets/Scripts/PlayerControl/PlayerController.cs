using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    public NavMeshAgent agent;
    public float baseSpeed;
    public float baseAcceleration;
    public GameObject bunnyTarget;
    public string targetType;
    private BunnyWander bunnyWander;

    private void Awake()
    {
            bunnyWander = GetComponent<BunnyWander>();
    }

    void Update()
    {


        //Si le lapin a une cible
        if (agent.enabled)
        {
            agent.speed = baseSpeed * BoucleGameplay.speedMult;
            agent.acceleration = baseAcceleration * BoucleGameplay.speedMult;

            //Si l'agent est activé
            if (bunnyTarget != null)
            {
                //Si le lapin est arrivé
                if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending && agent.hasPath)
                {
                    if (targetType == "Collectible")
                    {
                        MoveToCollectible moveToCollectible = bunnyTarget.GetComponent<MoveToCollectible>(); ;
                        if (!moveToCollectible.isOccupied)
                        {
                            BreakCollectible breakCollectible = bunnyTarget.GetComponent<BreakCollectible>();
                            moveToCollectible.isOccupied = true;
                            breakCollectible.StartBreaking();
                        }

                    }
                    else if (targetType == "School")
                    {
                        //Rend le lapin invisible
                        SetVisible(false);
                        //Commence à apprendre au lapin
                        School school = bunnyTarget.GetComponent<School>();
                        school.StartCoroutine(school.WaitLearn(gameObject));
                    }
                    else if (targetType == "House")
                    {
                        SetVisible(false);
                    }
                    else if (targetType == "Construction")
                    {
                        GetComponent<Collider>().enabled = false;
                        GetComponent<NavMeshAgent>().enabled = false;
                        bunnyWander.enabled = false;
                    }
                    bunnyTarget = null;
                    

                }
            }
        }
    }
    public void MoveToTarget()
    {
        //Le lapin va vers le GO cible
        bunnyWander.enabled = false;
        agent.ResetPath();
        agent.SetDestination(bunnyTarget.transform.position);
    }

    public void SetVisible(bool visible)
    {
        GameObject skin = transform.Find("Skin").gameObject;
        skin.SetActive(visible);
        GetComponent<Collider>().enabled = visible;
        GetComponent<NavMeshAgent>().enabled = visible;
        bunnyWander.enabled = visible;
    }
}