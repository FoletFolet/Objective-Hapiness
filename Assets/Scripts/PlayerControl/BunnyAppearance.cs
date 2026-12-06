using UnityEngine;

public class BunnyAppearance : MonoBehaviour
{
    // Les 6 couches du lapin
    public SpriteRenderer outlineImage;
    public SpriteRenderer bodyImage;
    public SpriteRenderer earsImage;
    public SpriteRenderer eyesImage;
    public SpriteRenderer mouthImage;
    public SpriteRenderer clothesImage;

    // Listes par métier (0 Bucheron, 1 Mineur, 2 Cueilleur, 3 Macon, 4 Vagabond)
    public Sprite[] outlineList;
    public Sprite[] earsList;
    public Sprite[] clothesList;

    //Liste des noms
    public string[] nameList;
    public string[] lumberList;
    public string[] minerList;
    public string[] foodList;
    public string[] masonList;

    // Corps commun aux 4 métiers
    public Sprite coreBody;

    // Sprites du bébé
    public Sprite babyBody;
    public Sprite babyEyes;
    public Sprite pacifier;

    // Listes pour le hasard
    public Sprite[] eyesList;
    public Sprite[] mouthList;
    public Color[] colorList;

    Sprite randomEyes;
    Sprite randomMouth;
    Color randomColor;
    string randomName;
    BunnyScript bunnyscript;

    void Awake()
    {
        bunnyscript = GetComponent<BunnyScript>();

        // Tirage au hasard à la naissance
        randomEyes = eyesList[Random.Range(0, eyesList.Length)];
        randomMouth = mouthList[Random.Range(0, mouthList.Length)];
        randomColor = colorList[Random.Range(0, colorList.Length)];
        randomName = nameList[Random.Range(0, nameList.Length)];
        bunnyscript.bunnyName = randomName;
        ChangeJob((int)bunnyscript.job);
        UpdateName();
        GetComponent<ShowName>().setText();
    }

    public void ChangeJob(int job)
    {
        // Contour du métier
        outlineImage.sprite = outlineList[job];

        if (job == 4)
        {
            //Bébé
            bodyImage.sprite = babyBody;
            eyesImage.sprite = babyEyes;
            mouthImage.sprite = pacifier;
            earsImage.sprite = null;
            clothesImage.sprite = null;
        }
        else
        {
            //Les 4 métiers
            bodyImage.sprite = coreBody;
            eyesImage.sprite = randomEyes;
            mouthImage.sprite = randomMouth;
            earsImage.sprite = earsList[job];
            clothesImage.sprite = clothesList[job];

            //Le bûcheron n'a pas de bouche
            if (job == 0)
            {
                mouthImage.sprite = null;
            }
        }
        bodyImage.material.SetColor("_Color", randomColor);
        earsImage.material.SetColor("_Color", randomColor);
    }

    public void UpdateName()
    {
        string job = bunnyscript.job.ToString();
        switch (job)
        {
            case "Bucheron":
                bunnyscript.bunnyName = randomName + " " + lumberList[Random.Range(0, lumberList.Length)];
                break;
            case "Mineur":
                bunnyscript.bunnyName = randomName + " " + minerList[Random.Range(0, minerList.Length)];
                break;
            case "Cueilleur":
                bunnyscript.bunnyName = randomName + " " + foodList[Random.Range(0, foodList.Length)];
                break;
            case "Macon":
                bunnyscript.bunnyName = randomName + " " + masonList[Random.Range(0, masonList.Length)];
                break;
        }

        GetComponent<ShowName>().setText();
    }
}