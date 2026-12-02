using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    public NavMeshAgent agent;
    public float maxSpeed;
    private MoveToCollectible moveToCollectible;
    public GameObject bunnyTarget;
    public string targetType;

    void Update()
    {
        agent.speed = maxSpeed * BoucleGameplay.speedMult;
        //Si le bunny a une cible
        if (bunnyTarget != null)
        {
            //SI c'est le jour
            if (BoucleGameplay.dayState == "Jour")
            {
                //Si le bunny est arrivé
                moveToCollectible = bunnyTarget.GetComponent<MoveToCollectible>();
                if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending && agent)
                {
                    if (targetType == "Collectible" && !moveToCollectible.isOccupied)
                    {
                        BreakCollectible breakCollectible = bunnyTarget.GetComponent<BreakCollectible>();
                        moveToCollectible.isOccupied = true;
                        breakCollectible.StartBreaking();
                    }
                    else if (targetType == "Build") { }
                }
            }
            else
            {
                //Si le bunny est arrivé
                if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending)
                {
                    GetComponentInChildren<SpriteRenderer>().enabled = false;
                    GetComponent<Collider>().enabled = false;
                    GetComponent<NavMeshAgent>().enabled = false;
                    bunnyTarget = null;
                }
            }

        }
    }
    public void MoveToTarget()
    {
        //Le bunny va vers le GO cible
        agent.SetDestination(bunnyTarget.transform.position);
    }
}