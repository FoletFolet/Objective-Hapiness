using UnityEditor.Rendering;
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
            // Bébé
            bodyImage.sprite = babyBody;
            bodyImage.color = randomColor;
            eyesImage.sprite = babyEyes;
            mouthImage.sprite = pacifier;
            earsImage.sprite = null;
            clothesImage.sprite = null;
        }
        else
        {
            // Les 4 métiers
            bodyImage.sprite = coreBody;
            bodyImage.color = randomColor;
            eyesImage.sprite = randomEyes;
            mouthImage.sprite = randomMouth;
            earsImage.sprite = earsList[job];
            earsImage.color = randomColor;
            clothesImage.sprite = clothesList[job];

            // Le bûcheron n'a pas de bouche
            if (job == 0)
            {
                mouthImage.sprite = null;
            }
        }
    }
}

/*using UnityEngine;
using UnityEngine.UI;

public class BunnyAppearance : MonoBehaviour
{
    //Les couches vers lesquels on envoie les images
    public SpriteRenderer outlineImage;
    public SpriteRenderer bodyImage;
    public SpriteRenderer earsImage;
    public SpriteRenderer eyesImage;
    public SpriteRenderer mouthImage;
    public SpriteRenderer clothesImage;

    //Liste des appartenances aux métiers (et le contour du bébé)
    public Sprite[] outlineList;
    public Sprite[] earsList;
    public Sprite[] clothesList;

    //Les appartenances au bébé
    public Sprite babyBody;
    public Sprite babyEyes;
    public Sprite pacifier;

    //Les images qui seront piochés au hasard pour donner de la diversité
    public Sprite[] eyesList;
    public Sprite[] mouthList;
    public Color[] colorList;
        
    Sprite randomEyes;
    Sprite randomMouth;
    Color randomColor;

    void Awake()
    {
        //Pique au hasard (yeux, bouches et la couleur pour le contour) et stock dans ces variables
        randomEyes = eyesList[Random.Range(0, eyesList.Length)];
        randomMouth = mouthList[Random.Range(0, mouthList.Length)];
        randomColor = colorList[Random.Range(0, colorList.Length)];
    }
    
    public void ChangeJob(int job)
    {
        //Application du hasard sur le contour
        outlineImage.sprite = outlineList[job];
        outlineImage.color = randomColor;

        if (job == 4)
        {
            //Quand c'est le bébé
            bodyImage.enabled = true;
            bodyImage.sprite = babyBody;
            earsImage.enabled = false;
            clothesImage.enabled = false;
            eyesImage.sprite = babyEyes;
            mouthImage.enabled = true;
            mouthImage.sprite = pacifier;
        }
        else
        {
            //Quand c'est les métiers
            bodyImage.enabled = false;
            earsImage.enabled = true;
            earsImage.sprite = earsList[job];
            clothesImage.enabled = true;
            clothesImage.sprite = clothesList[job];
            eyesImage.sprite = randomEyes;

            //Le bucheron a déjà une bouche sur sa couche vêtement donc on enlève la bouche au hasard ici
            if (job == 0)
            {
                mouthImage.enabled = false;
            }
            else
            {
                mouthImage.enabled = true;
                mouthImage.sprite = randomMouth;
            }
        }
    }
}*/
