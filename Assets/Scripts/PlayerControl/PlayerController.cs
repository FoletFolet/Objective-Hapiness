using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    public NavMeshAgent agent;

    public GameObject bunnyTarget;

    void Update()
    {
        //Le bunny va vers le GO cible
        if (bunnyTarget != null) agent.SetDestination(bunnyTarget.transform.position);

        if (agent.remainingDistance <= agent.stoppingDistance && agent.velocity == new Vector3(0,0,0))
        {

        }
    }
}