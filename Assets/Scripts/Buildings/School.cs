using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class School : MonoBehaviour
{
    public int learnTime;
    private GameObject panel;

    private void Awake()
    {
        panel = GameObject.Find("Panel_School");
        panel.SetActive(false);
    }
    private void OnMouseDown()
    {   
        panel.SetActive(true);
    }

    public static void LearnBunny(GameObject bunny, string futureJob)
    {
        BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
        bunnyScript.isWorking = true;

        //Définit l'école la plus proche
        List<GameObject> schools = FindObjectsByType<School>().Select(s => s.gameObject).OrderBy(s => (s.transform.position - bunny.transform.position).sqrMagnitude).ToList();
        PlayerController playerController = bunny.GetComponent<PlayerController>();
        //Déplace le lapin
        playerController.bunnyTarget = schools[0];
        playerController.targetType = "School";
        playerController.MoveToTarget();
    }
}
