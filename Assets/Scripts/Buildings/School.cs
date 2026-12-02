using UnityEngine;
using System.Collections.Generic;

public class School : MonoBehaviour
{
    public int learnTime;
    private GameObject panel;

    private void Awake()
    {
        panel = GameObject.Find("Panel_School");
        panel.SetActive(false);
    }
    private void OnMouseDown()
    {   
        panel.SetActive(true);
    }

    public static void LearnBunny(GameObject bunny, string futureJob)
    {
        BunnyScript bunnyScript = bunny.GetComponent<BunnyScript>();
        bunnyScript.isWorking = true;
        Debug.Log("b");
    }
}
