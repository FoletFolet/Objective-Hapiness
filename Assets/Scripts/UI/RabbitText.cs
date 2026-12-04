using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RabbitText : MonoBehaviour
{
    public TMP_Text text;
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
        switch (job)
        {
            case jobs.Bucheron:
                foreach (GameObject bunny in bunnies)
                {
                    if (bunny.GetComponent<BunnyScript>().job.ToString() != "Bucheron") bunnies.Remove(bunny);
                }
                break;
            case jobs.Mineur:
                break;
            case jobs.Cueilleur:
                break;
            case jobs.Macon:
                break;
            case jobs.Vagabond:
                break;
        }
        text.text = bunnies.ToString();
    }
}
