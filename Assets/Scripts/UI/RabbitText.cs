using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RabbitText : MonoBehaviour
{
    private TMP_Text text;
    private enum jobs
    {
        Bucheron,
        Mineur,
        Cueilleur,
        Macon,
        Vagabond,
        Tout
    }
    [SerializeField] private jobs job;
    void Start()
    {
        text = GetComponent<TMP_Text>();
        UpdateText();
    }

    public void UpdateText()
    {
        List<GameObject> bunnies = GameObject.FindGameObjectsWithTag("Bunny").ToList();
        List<GameObject> OKbunnies = new List<GameObject>();
        switch (job)
        {
            case jobs.Bucheron:
                foreach (GameObject bunny in bunnies)
                {
                    if (bunny.GetComponent<BunnyScript>().job.ToString() == "Bucheron") OKbunnies.Add(bunny);
                }
                break;
            case jobs.Mineur:
                foreach (GameObject bunny in bunnies)
                {
                    if (bunny.GetComponent<BunnyScript>().job.ToString() == "Mineur") OKbunnies.Add(bunny);
                }
                break;
            case jobs.Cueilleur:
                foreach (GameObject bunny in bunnies)
                {
                    if (bunny.GetComponent<BunnyScript>().job.ToString() == "Cueilleur") OKbunnies.Add(bunny);
                }
                break;
            case jobs.Macon:
                foreach (GameObject bunny in bunnies)
                {
                    if (bunny.GetComponent<BunnyScript>().job.ToString() == "Macon") OKbunnies.Add(bunny);
                }
                break;
            case jobs.Vagabond:
                foreach (GameObject bunny in bunnies)
                {
                    if (bunny.GetComponent<BunnyScript>().job.ToString() == "Vagabond") OKbunnies.Add(bunny);
                }
                break;
            case jobs.Tout:
                OKbunnies = bunnies;
                break;
        }
        text.text = OKbunnies.Count.ToString();
    }
}
