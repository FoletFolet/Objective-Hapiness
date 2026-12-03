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

    void Awake()
    {
        // Tirage au hasard à la naissance
        randomEyes = eyesList[Random.Range(0, eyesList.Length)];
        randomMouth = mouthList[Random.Range(0, mouthList.Length)];
        randomColor = colorList[Random.Range(0, colorList.Length)];
    }

    public void ChangeJob(int job)
    {
        // Contour du métier, avec la couleur au hasard
        outlineImage.sprite = outlineList[job];
        outlineImage.color = randomColor;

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
    }
}