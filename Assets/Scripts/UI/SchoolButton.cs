using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SchoolButton : MonoBehaviour
{
    public enum jobs
    {
        Bucheron,
        Mineur,
        Cueilleur,
        Macon,
        Vagabond
    }
    private jobs job;
    private  Button button;

    private ToggleGroup toggleGroupJob;
    private ToggleGroup toggleGroupPeople;

    private void Awake()
    {
        toggleGroupJob = GameObject.Find("School_Job_TG").GetComponent<ToggleGroup>();
        toggleGroupPeople = GameObject.Find("School_People_TG").GetComponent<ToggleGroup>();
        button = GetComponent<Button>();
        button.onClick.AddListener(Clicked);
    }

    private void Clicked()
    {
        //Savoir quel métier apprendre à partir du ToggleGroup
        Toggle activeToggleJob = toggleGroupJob.GetFirstActiveToggle();
        job = (jobs)Enum.Parse(typeof(jobs), activeToggleJob.gameObject.name.Replace("Toggle_", ""));

        //Savoir quel type de lapin reconvertir
        Toggle activeTogglePeople = toggleGroupPeople.GetFirstActiveToggle();
        jobs target;

        //Si reconversion possible
        if (GameObject.FindObjectsByType<School>().Length < 2)
        {
            target = (jobs)Enum.Parse(typeof(jobs), "Vagabond");
        }
        else target = (jobs)Enum.Parse(typeof(jobs), activeTogglePeople.gameObject.name.Replace("Toggle_", ""));

        //Si métier de base est différent de celui de reconversion
        if (job.ToString() != target.ToString())
        {
            //liste de lapins apte à apprendre un métier
            List<GameObject> listBunny = GameObject.FindGameObjectsWithTag("Bunny").ToList();
            List<GameObject> targetBunny = new List<GameObject>();
            foreach (GameObject bunny in listBunny)
            {
                BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
                if (bunnyScript.job.ToString() == target.ToString() && !bunnyScript.isStudying)
                {
                    targetBunny.Add(bunny);
                }
            }
            //prend un lapin aléatoire correspondant
            if (targetBunny.Count > 0)
            {
                GameObject bunny = targetBunny[UnityEngine.Random.Range(0, targetBunny.Count)];
                bunny.GetComponent<BunnyScript>().isWorking = false;
                bunny.GetComponent<BunnyScript>().futureJob = job.ToString();
                School.LearnBunny(bunny);
            }
        }
    }
}
