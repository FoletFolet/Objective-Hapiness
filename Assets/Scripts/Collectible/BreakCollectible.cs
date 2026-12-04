using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class BreakCollectible : MonoBehaviour
{
    public int timeDestroy;
    public int ressourceQuantity;
    public int baseCooldown;
    public int Cooldown;
    AudioSource breakingTree; 
    public enum ressources
    {
        Wood,
        Stone,
        Food
    }
    public ressources ressource;

    private GameObject smoke;

    private void Start()
    {
        smoke = transform.Find("Smoke").gameObject;
        smoke.SetActive(false);

        //On prend l'audiosource
        breakingTree = GetComponent<AudioSource>();
    }
    public void StartBreaking()
    {
        StartCoroutine(BreakTimer());
    }

    public IEnumerator BreakTimer()
    {
        smoke.SetActive(true);

        //Le son joue si l'arbre est en train d'être cassé
        if (breakingTree != null) breakingTree.Play();

        float chrono = 0;
        while (chrono < timeDestroy)
        {
            if (!BoucleGameplay.isPaused)
            {
                chrono += Time.deltaTime * BoucleGameplay.speedMult;
            }
            yield return null;
        }
        Break();
    }

    public void Break()
    {
        smoke.SetActive(false);

        //Le son ne joue plus quand l'arbre n'est plus en train de se casser
        if (breakingTree != null) breakingTree.Stop();

        //Ajouter à nos ressources
        switch (ressource)
        {
            case ressources.Wood:
                Ressources.addWood(ressourceQuantity);
                break;
            case ressources.Stone:
                Ressources.addStone(ressourceQuantity);
                break;
            case ressources.Food:
                Ressources.addFood(ressourceQuantity);
                break;
        }
        //Rendre l'objet invisible et non interragissable
        GetComponentInChildren<SpriteRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;
        GetComponent<NavMeshObstacle>().enabled = false;
        Cooldown = baseCooldown;
        //Le lapin peut recommencer à travailler
        GameObject bunny = GetComponent<MoveToCollectible>().assignedBunny;
        bunny.GetComponent<BunnyScript>().isWorking = false;

        //Reprise de l'errance du lapin
        bunny.GetComponent<BunnyWander>().enabled = true;
    }

    public void Timer()
    {
        Cooldown--;
        if (Cooldown == -1) Respawn();
    }

    public void Respawn()
    {
        //L'objet redevient visible et interragissable
        GetComponentInChildren<Renderer>().enabled = true;
        GetComponent<Collider>().enabled = true;
        GetComponent<NavMeshObstacle>().enabled = true;
    }
}
