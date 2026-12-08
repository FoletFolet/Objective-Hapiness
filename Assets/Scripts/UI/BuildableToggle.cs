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
            int availableBunnies = GameObject.FindGameObjectsWithTag("Bunny").Count(bunny => bunny.GetComponent<BunnyScript>().job.ToString() == "Macon" && !bunny.GetComponent<BunnyScript>().isTired && !bunny.GetComponent<BunnyScript>().isStudying && !bunny.GetComponent<BunnyScript>().isWorking);
            //Si on a assez de lapin disponibles, on peut placer le batiment
            if (availableBunnies >= macons)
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
