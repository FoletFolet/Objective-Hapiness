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
    public int baseWood;
    public int upgradeWood;
    private int wood;
    public int baseStone;
    public int upgradeStone;
    private int stone;
    public int baseFood;
    public int upgradeFood;
    private int food;
    public int macons;
    void Awake()
    {
        wood = baseWood;
        stone = baseStone;
        food = baseFood;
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
