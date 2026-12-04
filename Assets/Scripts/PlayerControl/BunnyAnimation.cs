using System;
using UnityEngine;
using UnityEngine.AI;

public class BunnyAnimation : MonoBehaviour
{
    NavMeshAgent agent;
    GameObject skin;
    [SerializeField] private float speed;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        skin = transform.Find("Skin").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (agent.velocity.magnitude > 0)
        {
            skin.transform.localPosition = new Vector3(0, 0.7f + Mathf.PingPong(Time.time * speed, 0.2f), 0);
        }
    }
}
