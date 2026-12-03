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
    public GameObject assignedBunny;

    private void OnMouseDown()
    {
        GameObject[] totalBunnies = GameObject.FindGameObjectsWithTag("Bunny");
        //Liste des lapins qui ont le rôle attendu, qui ne travaillent pas, n'étudient et qui ne sont pas fatigués
        List<GameObject> availableBunnies = new List<GameObject>();
        foreach (GameObject bunny in totalBunnies)
        {
            BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
            if (!bunnyScript.isWorking && !bunnyScript.isStudying && bunnyScript.job.ToString() == job.ToString() && !bunnyScript.isTired)
            {
                availableBunnies.Add(bunny);
            }
        }
        //Si la liste contient au moins un lapin, prend le lapin le plus proche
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
            assignedBunny = nearestBunny;
            //Définit la target du lapin le plus proche au collectible
            PlayerController playerController = assignedBunny.GetComponent<PlayerController>();
            playerController.bunnyTarget = transform.gameObject;
            playerController.targetType = "Collectible";
            playerController.MoveToTarget();
            BunnyScript bunnyScript = assignedBunny.GetComponent<BunnyScript>();
            bunnyScript.isWorking = true;

            //Désactive l'errance du lapin 
            assignedBunny.GetComponent<BunnyWander>().enabled = false;
        }

    }
}
