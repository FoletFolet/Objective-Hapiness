using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class School : MonoBehaviour
{
    public int learnTime;
    private static GameObject panel;
    private static GameObject school_People_TG;
    private static GameObject textSchool2;
    private static GameObject Arrow;
    private School school;

    private void Awake()
    {
        school = GetComponent<School>();

        if (panel == null)
        {
            panel = GameObject.Find("Panel_School");
            school_People_TG = GameObject.Find("School_People_TG");
            textSchool2 = GameObject.Find("Text School2");
            Arrow = GameObject.Find("SchoolArrow");
            panel.SetActive(false);
        }
    }
    private void OnMouseDown()
    {   
        if (school.enabled)
        {
            panel.SetActive(true);
            if (GameObject.FindObjectsByType<School>().Length >= 3)
            {
                school_People_TG.SetActive(true);
                textSchool2.SetActive(false);
                Arrow.SetActive(true);
            }
            else
            {
                school_People_TG.SetActive(false);
                textSchool2.SetActive(true);
                Arrow.SetActive(false);
            }
        }
    }

    public static void LearnBunny(GameObject bunny)
    {
        BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
        bunnyScript.isStudying = true;

        //Définit l'école la plus proche
        List<GameObject> schools = FindObjectsByType<School>().Select(s => s.gameObject).Where(s => s.GetComponent<School>().enabled).OrderBy(s => (s.transform.position - bunny.transform.position).sqrMagnitude).ToList();
        PlayerController playerController = bunny.GetComponent<PlayerController>();
        //Déplace le lapin
        playerController.bunnyTarget = schools[0];
        playerController.targetType = "School";
        playerController.MoveToTarget();
    }

    public IEnumerator WaitLearn(GameObject bunny)
    {
        float elapsed = 0;
        //Attendre learntime temps
        while (elapsed < learnTime)
        {
            elapsed += Time.deltaTime * BoucleGameplay.speedMult;
            yield return null;
        }
        //Met à jour le metier du lapin
        BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
        bunnyScript.isStudying = false;
        bunnyScript.job = (BunnyScript.Jobs)Enum.Parse(typeof(BunnyScript.Jobs), bunnyScript.futureJob);

        //Change l'apparence du Lapin
        BunnyAppearance bunnyAppearance = bunny.GetComponent<BunnyAppearance>();
        bunnyAppearance.UpdateName();
        bunnyAppearance.ChangeJob((int)bunnyScript.job);
        //Rend le lapin visible
        bunny.GetComponent<PlayerController>().SetVisible(true);

        //Met à jour les textes lapins
        List<RabbitText> bunnyText = GameObject.FindObjectsByType<RabbitText>().ToList();
        foreach (RabbitText rabbitText in bunnyText) rabbitText.UpdateText();
    }
}
