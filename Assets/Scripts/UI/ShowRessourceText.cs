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
        switch (ressource)
        {
            case ressources.wood:
                text.text = BT.wood.ToString();
                break;
            case ressources.stone:
                text.text = BT.stone.ToString();
                break;
            case ressources.food:
                text.text = BT.food.ToString();
                break;
            case ressources.mason:
                text.text = BT.macons.ToString();
                break;
            default:
                break;
        }
    }
}
