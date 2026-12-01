using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{

    public Camera cam;

    public NavMeshAgent agent;

    [SerializeField] private GameObject bunnyTarget;

    void Update()
    {
        //Quand on clique sur la carte, le bunny va vers ce point
        /*
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                        agent.SetDestination(hit.point);
            }
        }
        */

        //Le bunny va vers le GO cible
        if (bunnyTarget == null) return;
        agent.SetDestination(bunnyTarget.transform.position);
    }
}