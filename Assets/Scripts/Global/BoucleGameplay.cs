using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.XR;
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
    public static string dayState;
    public Image clockHand;
    public static float dayTime;

    [SerializeField] private int prosperityDie;
    [SerializeField] private int prosperityTired;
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
        //Sun.transform.eulerAngles = new Vector3(20 + dayTime * 100 / totalDayTime, 90f, 0f);

        //A la fin de la journée
        if (dayTime <= 0 && dayState == "Jour")
        {
            StartCoroutine(JourSuivant());
        }
    }
    public void Eat()
    {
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

                //MinusProsperity
                Ressources.addProsperity(prosperityDie);
            }
            RabbitText rbitText = rabbitText.GetComponent<RabbitText>();
            rbitText.UpdateText(ListBunny.Length - indexDead.Count);

        }
        //Enlève la nourriture
        Ressources.eat();
        //Passage au jour suivant
    }

    public void StopWorking()
    {
        //Envoie tout les lapins à la maison disponible la plus proche
        List<GameObject> ListBunny = GameObject.FindGameObjectsWithTag("Bunny").ToList();
        foreach (GameObject Bunny in ListBunny)
        {
            Bunny.GetComponent<BunnyScript>().isWorking = false;
            Bunny.GetComponent<BunnyScript>().isStudying = false;
            Bunny.GetComponent<PlayerController>().SetVisible(true);
            Bunny.GetComponent<BunnyWander>().enabled = false;
            Bunny.GetComponent<PlayerController>().bunnyTarget = null;
            if (Bunny.GetComponent<BunnyScript>().job.ToString() != "Vagabond") Bunny.GetComponent<BunnyScript>().isTired = true;
        }

        //empêche les lapins de continuer d'étudier
        List<School> schools = GameObject.FindObjectsByType<School>().ToList();
        foreach(School school in schools) school.StopAllCoroutines();

        //empêche les lapins de continuer de prendre des ressources
        List<BreakCollectible> BCs = GameObject.FindObjectsByType<BreakCollectible>().ToList();
        foreach (BreakCollectible bc in BCs) bc.StopAllCoroutines();
    }
    public void GoToSleep()
    {
        //Envoie tout les lapins à la maison disponible la plus proche
        List<GameObject> ListBunnyOutside = GameObject.FindGameObjectsWithTag("Bunny").ToList();
        List<House> Houses = new List<House>();
        foreach (House House in FindObjectsByType<House>().ToList())
        {
            if (!House.GetComponent<Construction>().enabled) Houses.Add(House);
        }
        foreach (GameObject bunny in ListBunnyOutside)
        {
            //Le vagabond ne va pas dormir
            if (bunny.GetComponent<BunnyScript>().job.ToString() == "Vagabond") continue;

            //Crée une liste de toutes les maisons en le triant en fonction de la distance
            List<House> HouseList = Houses.OrderBy(h => (h.transform.position - bunny.transform.position).sqrMagnitude).ToList();
            foreach (House house in HouseList)
            {
                if (house.currentResidents.Count < house.maxAvailable)
                {
                    //Met le lapin dans la maison si il a la place
                    house.currentResidents.Add(bunny);
                    bunny.GetComponent<PlayerController>().bunnyTarget = house.gameObject;
                    bunny.GetComponent<PlayerController>().targetType = "House";
                    bunny.GetComponent<PlayerController>().MoveToTarget();
                    break;
                }
            }
        }
    }

    IEnumerator JourSuivant()
    {
        dayTime = 0;
        dayState = "Nuit";
        StopWorking();
        GoToSleep();

        ClockHand ClockHand = clockHand.GetComponent<ClockHand>();
        ClockHand.StartCoroutine(ClockHand.BasePos());

        yield return new WaitForSeconds(0.2f);

        while (!bunnyHome())
        {
            yield return null;
        }

        //Attends 1.5s, puis redémarre la boucle
        yield return new WaitForSeconds(0.5f);
        Eat();
        //Attends 1.5s, puis redémarre la boucle
        yield return new WaitForSeconds(1.5f);

        //Enlève 1 jour au cooldown des collectibles
        GameObject[] listCollectibles = GameObject.FindGameObjectsWithTag("Collectible");
        foreach (GameObject collectible in listCollectibles)
        {
            BreakCollectible breakCollectible = collectible.GetComponent<BreakCollectible>();
            if (breakCollectible.Cooldown > 0) breakCollectible.Timer();
        }

        
        House[] Houses = FindObjectsByType<House>();
        foreach (House house in Houses)
        {
            //Pour tout les lapins dans une maison
            foreach(GameObject bunny in house.currentResidents)
            {
                //Ne change pas les composants du lapin si celui ci est mort
                if (bunny == null) continue;

                //Les lapins ne sont plus fatigués
                bunny.GetComponent<BunnyScript>().isTired = false;
                //Rend le bunny invisible et intengible
                bunny.GetComponent<PlayerController>().SetVisible(true);
                //Supprime la cible du bunny
                bunny.GetComponent<PlayerController>().bunnyTarget = null;
                bunny.GetComponent<PlayerController>().targetType = null;
                //Le lapin peut de nouveau gambader
                bunny.GetComponent<BunnyWander>().enabled = true;
            }
            //Vide les maisons
            house.currentResidents.Clear();
        }

        //Supprime la cible du bunny
        GameObject[] bunnies = GameObject.FindGameObjectsWithTag("Bunny");

        totalDayPassed++;
        dayTime = totalDayTime;
        dayState = "Jour";
        //Mise à jour du texte dayText
        dayText.GetComponent<DayText>().UpdateText();
        ClockHand.StartCoroutine(ClockHand.Rotate());
    }


    //Renvoie true si tout les lapins qui ne sont pas vagabonds sont dans une maison
    public bool bunnyHome()
    {
        GameObject[] bunnies = GameObject.FindGameObjectsWithTag("Bunny");

        foreach(GameObject bunny in bunnies)
        {
            //Si le lapin est un vagabond
            if (bunny.GetComponent<BunnyScript>().job.ToString() == "Vagabond") continue;
            //Si le lapin n'a pas trouvé de maison
            if (bunny.GetComponent<PlayerController>().bunnyTarget == null)
            {
                Ressources.addProsperity(prosperityTired);
                continue;
            }

            NavMeshAgent agent = bunny.GetComponent<NavMeshAgent>();
            if (agent == null || !agent.enabled) continue;
            if (agent.pathPending) return false;
            if (agent.remainingDistance > agent.stoppingDistance) return false;
        }
        return true;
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
