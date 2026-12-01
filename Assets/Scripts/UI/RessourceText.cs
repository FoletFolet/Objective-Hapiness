using TMPro;
using UnityEngine;

public class RessourceText : MonoBehaviour
{
    public enum ressources
    {
        Wood,
        Stone,
        Food
    }
    public ressources ressource;
    private TMP_Text text;
    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (ressource)
        {
            case ressources.Wood:
                text.text = Ressources.wood.ToString();
                break;
            case ressources.Stone:
                text.text = Ressources.stone.ToString();
                break;
            case ressources.Food:
                text.text = Ressources.food.ToString();
                break;
        }
    }
}
