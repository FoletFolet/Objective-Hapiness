using UnityEngine;
using UnityEngine.AI;

public class BunnyWander : MonoBehaviour
{
    public float radius = 8f;
    float waitTime;
    float timer;
    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        waitTime = Random.Range(2f, 6f);
    }

    void Update()
    {
        //Ne peut bouger que si il n'est pas en train de travailler
        if (!GetComponent<BunnyScript>().isWorking) timer += Time.deltaTime * BoucleGameplay.speedMult;

        //Temps est écoulé > nouvelle destination au hasard
        if (timer >= waitTime)
        {
            timer = 0f;
            waitTime = Random.Range(2f, 6f);

            Vector3 point = transform.position + Random.insideUnitSphere * radius;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(point, out hit, radius, NavMesh.AllAreas) && agent.enabled)
            {
                agent.SetDestination(hit.position);
            }
        }
    }
}