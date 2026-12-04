using UnityEngine;
using static TreeAppearance;

public class TreeAppearance : MonoBehaviour
{

    public enum treeEvolution
    {
        Sapling, 
        Middle, 
        Adult, 
        AdultCarrot
    }

    public treeEvolution trees;

    public GameObject[] treeEvolutionPhases;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        /*switch (Tree_Evolution)
        {
            case Tree_Evolution.Sapling:
                
                break;
            case Tree_Evolution.Middle:
                
                break;
            case Tree_Evolution.Adult:
                
                break;
            case Tree_Evolution.AdultCarrot:
                
                break;
        }*/
    }
}
