using System;
using UnityEngine;

public class Ressources : MonoBehaviour
{
    public static int wood;
    public static int stone;
    public static int food;

    public int baseWood;
    public int baseStone;
    public int baseFood;

    //Nombre de base de chaques ressources
    private void Awake()
    {
        wood = baseWood;
        stone = baseStone;
        food = baseFood;
    }

    //Fonction qui donne à manger aux lapins
    public static void eat()
    {
        food -= Math.Min(GameObject.FindGameObjectsWithTag("Bunny").Length,food);
    }
}
