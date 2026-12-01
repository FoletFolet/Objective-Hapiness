using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class MoveToCollectible : MonoBehaviour
{
    public bool isOccupied;
    public enum jobs
    {
        Bucheron,
        Mineur,
        Cueilleur
    }
    public jobs job;

    private void OnMouseDown()
    {
        GameObject[] totalBunnies = GameObject.FindGameObjectsWithTag("Bunny");
        //Liste des lapins qui ont le rôle attendu et qui sont disponibles
        List<GameObject> availableBunnies = new List<GameObject>();
        foreach (GameObject bunny in totalBunnies)
        {
            BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
            if (!bunnyScript.isWorking && bunnyScript.job.ToString() == job.ToString())
            {
                availableBunnies.Add(bunny);
            }
        }
        //Si la liste contient au moins un lapin, prnd le lapin le plus proche
        if (availableBunnies.Count > 0)
        {
            GameObject nearestBunny = availableBunnies[0];
            foreach (GameObject bunny in  availableBunnies)
            {
                if (Vector3.Distance(transform.position, nearestBunny.transform.position) > Vector3.Distance(transform.position, bunny.transform.position))
                {
                    nearestBunny = bunny;
                }
            }
            //Définit la target du lapin le plus proche au collectible
            PlayerController playerController = nearestBunny.GetComponent<PlayerController>();
            playerController.bunnyTarget = transform.gameObject;
            BunnyScript bunnyScript = nearestBunny.GetComponent<BunnyScript>();
            bunnyScript.isWorking = true;
        }

    }
}
