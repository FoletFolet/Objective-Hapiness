using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    public static string dayState;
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
            Bunny.GetComponent<PlayerController>().bunnyTarget = null;
            if (Bunny.GetComponent<BunnyScript>().job.ToString() != "Vagabond") Bunny.GetComponent<BunnyScript>().isTired = true;
        }
    }
    public void GoToSleep()
    {
        //Envoie tout les lapins à la maison disponible la plus proche
        List<GameObject> ListBunnyOutside = GameObject.FindGameObjectsWithTag("Bunny").ToList();
        List<House> Houses = FindObjectsByType<House>().ToList();
        foreach (House House in Houses)
        {
            if (House.GetComponent<Construction>().enabled) Houses.Remove(House);
        }
        foreach (GameObject bunny in ListBunnyOutside)
        {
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

        yield return null;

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

        //Vide les maisons
        House[] Houses = FindObjectsByType<House>();
        foreach(House house in Houses) house.currentResidents.Clear();

        //Supprime la cible du bunny
        GameObject[] bunnies = GameObject.FindGameObjectsWithTag("Bunny");
        //Rend le bunny invisible et intengible
        foreach (GameObject bunny in bunnies)
        {
            bunny.GetComponent<PlayerController>().bunnyTarget = null;
            bunny.GetComponent<BunnyScript>().isTired = false;
            bunny.GetComponentInChildren<SpriteRenderer>().enabled = true;
            bunny.GetComponent<Collider>().enabled = true;
            bunny.GetComponent<NavMeshAgent>().enabled = true;
        }

        totalDayPassed++;
        dayTime = totalDayTime;
        dayState = "Jour";
        //Mise à jour du texte dayText
        dayText.GetComponent<DayText>().UpdateText();
        ClockHand.StartCoroutine(ClockHand.Rotate());
    }

    public bool bunnyHome()
    {
        GameObject[] bunnies = GameObject.FindGameObjectsWithTag("Bunny");

        foreach(GameObject bunny in bunnies)
        {
            if (bunny.GetComponent<BunnyScript>().job.ToString() == "Vagabond") continue;

            NavMeshAgent agent = bunny.GetComponent<NavMeshAgent>();
            if (!agent.enabled || agent == null) continue;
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
