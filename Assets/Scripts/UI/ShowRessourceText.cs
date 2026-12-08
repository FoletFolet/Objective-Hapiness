using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShowRessourcesText : MonoBehaviour
{
    public GameObject toggle;
    private TMP_Text text;

    private enum ressources
    {
        wood,
        stone,
        food,
        mason
    }
    [SerializeField] private ressources ressource;
    private BuildableToggle BT;

    private void Awake()
    {
        BT = toggle.GetComponent<BuildableToggle>();
        text = GetComponent<TMP_Text>();
    }
    public void UpdateText()
    {
        bool enough = false;
        //Affiche le nombre de ressources
        switch (ressource)
        {
            case ressources.wood:
                text.text = BT.wood.ToString();
                if (BT.wood <= Ressources.wood) enough = true;
                break;
            case ressources.stone:
                text.text = BT.stone.ToString();
                if (BT.stone <= Ressources.stone) enough = true;
                break;
            case ressources.food:
                text.text = BT.food.ToString();
                if (BT.food <= Ressources.food) enough = true;
                break;
            case ressources.mason:
                text.text = BT.macons.ToString();
                int macons = GameObject.FindGameObjectsWithTag("Bunny").Count(bunny => bunny.GetComponent<BunnyScript>().job.ToString() == "Macon" && !bunny.GetComponent<BunnyScript>().isTired && !bunny.GetComponent<BunnyScript>().isStudying && !bunny.GetComponent<BunnyScript>().isWorking);
                if (BT.macons <= macons) enough = true;
                break;
            default:
                break;
        }


        //Affiche le texte en vert si assez de ressources et en rouge sinon
        Color color;
        if (enough) color = Color.green;
        else color = Color.red;

        text.faceColor = color;
        text.outlineColor = color;
        text.color = color;
    }
}
