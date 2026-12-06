using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class Ressources : MonoBehaviour
{
    public static int wood;
    public static int stone;
    public static int food;
    public static int prosperity;

    [SerializeField] private int baseWood;
    [SerializeField] private int baseStone;
    [SerializeField] private int baseFood;

    private static ProsperitySlider prosperitySlider;
    private static RessourceText woodText;
    private static RessourceText stoneText;
    private static RessourceText foodText;

    private static GameObject panel;
    private void Awake()
    {
        panel = GameObject.Find("Panel_End");
        //Nombre de base de chaques ressources
        wood = baseWood;
        stone = baseStone;
        food = baseFood;
    }
    private void Start()
    {
        prosperitySlider = GameObject.FindAnyObjectByType<ProsperitySlider>();
        woodText = GameObject.Find("WoodText").GetComponent<RessourceText>();
        stoneText = GameObject.Find("StoneText").GetComponent<RessourceText>();
        foodText = GameObject.Find("FoodText").GetComponent<RessourceText>();
    }

    //Fonction qui donne à manger aux lapins
    public static void eat()
    {
        addFood(-math.min(GameObject.FindGameObjectsWithTag("Bunny").Length, food));  
    }

    public static void addWood(int value)
    {
        wood += value;
        wood = math.max(wood, 0);
        woodText.setValue();
    }

    public static void addStone(int value)
    {
        stone += value;
        stone = math.max(stone, 0);
        stoneText.setValue();
    }

    public static void addFood(int value)
    {
        food += value;
        food = math.max(food, 0);
        foodText.setValue();
    }

    public static void addProsperity(int value)
    {
        prosperity += value;
        prosperity = Math.Clamp(prosperity,0, 100);
        prosperitySlider.setValue();
        if (prosperity ==  100)
        {
            panel.SetActive(true);
            panel.GetComponent<Panel_End>().setText(true);
        }
    }
}
