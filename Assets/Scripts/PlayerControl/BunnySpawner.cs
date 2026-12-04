using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BunnySpawner : MonoBehaviour
{
    [SerializeField] private GameObject bunnyPrefab;
    [SerializeField] private float spawnInterval = 45f;
    private float time = 0;
    private void Update()
    {
        if (time < spawnInterval && BoucleGameplay.dayState == "Jour" && !BoucleGameplay.isPaused)
        {
            time += Time.deltaTime * BoucleGameplay.speedMult;
        }
        if (time > spawnInterval)
        {
            SpawnBunny();
            Ressources.addProsperity(1);
            time = 0;
        }
    }
    private void SpawnBunny()
    {
        Vector3 spawnPosition = transform.position;
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            spawnPosition = hit.position;
        }

        Instantiate(bunnyPrefab, spawnPosition, bunnyPrefab.transform.rotation);
    }
}