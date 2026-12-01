using UnityEngine;
using UnityEngine.UI;

public class Construction : MonoBehaviour
{
    public enum Buildings
    {
        House,
        School,
        Farm,
        Library,
        Museum
    }
    public Buildings building;
    private SpriteRenderer spriteRenderer;
    public Sprite construction;
    public Sprite BaseImage;
    public int constructionTime;
    public float chrono;
    public bool built;
    public int workingBunnies;
    public int neededBunnies;
    private ToggleGroup toggleGroup;

    private void Awake()
    {
        toggleGroup = GameObject.Find("BuildabeToggleGroup").GetComponent<ToggleGroup>();
        chrono = 0;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        GameObject build;
        switch (building)
        {
            case Buildings.House:
                build = GameObject.Find("House_Icon");
                break;
            case Buildings.School:
                build = GameObject.Find("School_Icon");
                break;
            case Buildings.Farm:
                build = GameObject.Find("Farm_Icon");
                break;
            case Buildings.Library:
                build = GameObject.Find("Library_Icon");
                break;
            case Buildings.Museum:
                build = GameObject.Find("Museum_Icon");
                break;
            default:
                build = GameObject.Find("House_Icon");
                break;
        }
        neededBunnies = build.GetComponent<BuildableToggle>().macons;
        Debug.Log(neededBunnies);
    }
    // Update is called once per frame
    void Update()
    {
        //Si assez de macons travaillent, on incrémente le minuteur
        if (workingBunnies == neededBunnies && chrono < constructionTime && !built) chrono += Time.deltaTime * BoucleGameplay.speedMult;

        //Quand le temps est écoulé
        if (chrono >= constructionTime) ConstructionFinished();
    }

    public void OnPlaced()
    {
        spriteRenderer.sprite = construction;
    }

    public void ConstructionFinished()
    {
        built = true;
        spriteRenderer.sprite = BaseImage;

    }
}
