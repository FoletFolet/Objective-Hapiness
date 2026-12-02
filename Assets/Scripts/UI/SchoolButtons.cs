using NUnit.Framework;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SchoolButtons : MonoBehaviour
{
    public enum jobs
    {
        Bucheron,
        Mineur,
        Cueilleur,
        Macon
    }
    public jobs job;
    private  Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Clicked);
    }

    private void Clicked()
    {
        List<GameObject> listBunny = GameObject.FindGameObjectsWithTag("Bunny").ToList();
        List<GameObject> babyBunny = new List<GameObject>();
        //liste de lapins apte à apprendre un métier
        foreach (GameObject bunny in listBunny)
        {
            BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
            if (bunnyScript.job.ToString() == "Vagabond" && !bunnyScript.isWorking)
            {
                babyBunny.Add(bunny);
            }
        }
        //prend le bébé lapin le plus proche si il existe
        if (babyBunny.Count > 0)
        {

            School.LearnBunny(babyBunny[0], job.ToString());
        }
    }
}
