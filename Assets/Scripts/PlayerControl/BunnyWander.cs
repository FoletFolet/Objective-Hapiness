using UnityEngine;
using UnityEngine.AI;

public class BunnyWander : MonoBehaviour
{
    public float radius = 8f;
    float waitTime = 3f;
    float timer;
    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        //Temps est écoulé > nouvelle destination au hasard
        if (timer >= waitTime)
        {
            timer = 0f;
            waitTime = Random.Range(2f, 6f);

            Vector3 point = transform.position + Random.insideUnitSphere * radius;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(point, out hit, radius, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }
    }
}