using System.Collections;
using UnityEngine;

public class BunnySpawner : MonoBehaviour
{
    [SerializeField] private GameObject bunnyPrefab;
    [SerializeField] private float spawnInterval = 45f;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);

        while (true)
        {
            Instantiate(bunnyPrefab, transform.position, bunnyPrefab.transform.rotation);
            yield return wait;

            //On joue une première fois et on attend 45 secondes avant de re-éxécuter la boucle
        }
    }
}