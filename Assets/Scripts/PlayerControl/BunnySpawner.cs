using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BunnySpawner : MonoBehaviour
{
    [SerializeField] private GameObject bunnyPrefab;
    [SerializeField] private float spawnInterval = 45f;

    private IEnumerator Start()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);

        while (true)
        {
            yield return wait;
            SpawnBunny();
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