using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BunnySpawner : MonoBehaviour
{
    [SerializeField] private GameObject bunnyPrefab;
    [SerializeField] private float spawnInterval = 45f;
    private float time = 0;
    [SerializeField] private GameObject terrier;
    private Animator animator;

    private void Awake()
    {
        animator = terrier.GetComponent<Animator>();
    }

    private void Update()
    {
        if (time < spawnInterval && BoucleGameplay.dayState == "Jour" && !BoucleGameplay.isPaused)
        {
            time += Time.deltaTime * BoucleGameplay.speedMult;
        }
        if (time > spawnInterval)
        {
            time = 0;
            animator.SetTrigger("Spawn");
            Invoke("SpawnBunny", 0.5f);
        }
    }
    private void SpawnBunny()
    {
        Vector3 spawnPosition = transform.position;
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            spawnPosition = hit.position + new Vector3(0f, 0f, -0.2f);
        }

        Instantiate(bunnyPrefab, spawnPosition, bunnyPrefab.transform.rotation);
        Ressources.addProsperity(1);
    }
}