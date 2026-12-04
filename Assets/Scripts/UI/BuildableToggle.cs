using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection;

public class BuildableToggle : MonoBehaviour
{
    public enum buildables
    {
        House,
        School,
        Farm,
        Library,
        Museum
    }

    public buildables buildable;
    public GameObject Pointer;
    private Toggle toggle;
    public int upgradeWood;
    public int wood;
    public int upgradeStone;
    public int stone;
    public int upgradeFood;
    public int food;
    public int macons;
    private GameObject cancelButton;
    void Awake()
    {
        cancelButton = GameObject.Find("CancelBuild");
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(checkIfOn); 
    }

    private void checkIfOn(bool value)
    {
        //Si le toggle est actif, afficher le pointeur (pour placer le batiment)
        if (value && (Ressources.wood >= wood && Ressources.stone >= stone && Ressources.food >= food))
        {
            GameObject[] totalBunnies = GameObject.FindGameObjectsWithTag("Bunny");
            //Liste de lapins maçons disponibles
            List<GameObject> availableBunnies = new List<GameObject>();
            foreach (GameObject bunny in totalBunnies)
            {
                BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
                if (!bunnyScript.isWorking && bunnyScript.job.ToString() == "Macon" && !bunnyScript.isTired)
                {
                    availableBunnies.Add(bunny);
                }
            }
            //Si on a assez de lapin disponibles, on peut placer le batiment
            if (availableBunnies.Count >= macons)
            {
                cancelButton.SetActive(true);
                PointerScript pointerScript = Pointer.GetComponent<PointerScript>();
                pointerScript.UpdateBuilding(buildable.ToString());
            }
        }
        else toggle.isOn = false;
    }
    public void UseRessources()
    {
        //Enlève les ressources du joueur
        Ressources.addWood(-wood);
        Ressources.addStone(-stone);
        Ressources.addFood(-food);
        //Ajoute du prix pour les prochain builds
        wood += upgradeWood;
        stone += upgradeStone;
        food += upgradeFood;
    }
}
