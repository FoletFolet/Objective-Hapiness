using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoucleGameplay : MonoBehaviour
{
    public GameObject Sun;
    public static bool isPaused;
    public int baseSpeedMult;
    public static int speedMult;
    public static int totalDayTime;
    public int _totalDayTime;
    public static int totalDayPassed;
    public TMP_Text dayText;
    public TMP_Text rabbitText;
    public string dayState;
    public Image clockHand;
    public static float dayTime;
    void Awake()
    {
        totalDayTime = _totalDayTime;
        dayTime = totalDayTime;
        ClockHand ClockHand = clockHand.GetComponent<ClockHand>();
        ClockHand.StartCoroutine(ClockHand.Rotate());
        totalDayPassed = 1;
        speedMult = baseSpeedMult;
        dayState = "Jour";
    }

    void Update()
    {
        //Le timer continue tant qu'il fait jour et que le jeu n'est pas en pause
        if (!isPaused && dayState == "Jour") dayTime -= Time.deltaTime * speedMult;

        //Soleil qui fait une rotation lors de la journée
        Sun.transform.eulerAngles = new Vector3(50f, dayTime*360/totalDayTime, 0f);

        //A la fin de la journée
        if (dayTime <= 0 && dayState == "Jour")
        {
            dayTime = 0;
            dayState = "Nuit";
            GoToSleep();
            //Si le nombre de nourriture est insuffisant, on tue la différence de Lapin (choisis au hasard)
            GameObject[] ListBunny = GameObject.FindGameObjectsWithTag("Bunny");
            if (Ressources.food < ListBunny.Length)
            {
                //Choisis X lapins aléatoirement
                List<int> indexDead = new List<int>();
                for (int i = 0; i < ListBunny.Length - Ressources.food; i++)
                {
                    int currentDead = Random.Range(0, ListBunny.Length);
                    while (indexDead.Contains(currentDead))
                    {
                        currentDead = Random.Range(0, ListBunny.Length);
                    }
                    indexDead.Add(currentDead);
                    //Tue le lapin
                    Destroy(ListBunny[currentDead]);
                }
                RabbitText rbitText = rabbitText.GetComponent<RabbitText>();
                rbitText.UpdateText(ListBunny.Length - indexDead.Count);

            }
            //Enlève la nourriture
            Ressources.eat();
            //Passage au jour suivant
            totalDayPassed++;
            
            ClockHand ClockHand = clockHand.GetComponent<ClockHand>();
            ClockHand.StartCoroutine(ClockHand.BasePos());

            StartCoroutine(JourSuivant());
        }
    }

    public void GoToSleep()
    {
        //Envoie tout les lapins à la maison disponible la plus proche
    }

    IEnumerator JourSuivant()
    {
        //Attends 1.5s, puis redémarre la boucle
        yield return new WaitForSeconds(1.5f);

        dayTime = totalDayTime;
        dayState = "Jour";
        //Mise à jour du texte dayText
        dayText.GetComponent<DayText>().UpdateText();
        ClockHand ClockHand = clockHand.GetComponent<ClockHand>();
        ClockHand.StartCoroutine(ClockHand.Rotate());
    }

    public static void setSpeedMult(int speedMulti)
    {
        speedMult = speedMulti;
    }

    public static void pauseGame(bool value)
    {
        isPaused = value;
    }
}
