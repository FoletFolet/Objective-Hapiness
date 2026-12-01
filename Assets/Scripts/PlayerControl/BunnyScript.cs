using UnityEngine;

public class BunnyScript : MonoBehaviour
{
    public enum Jobs
    {
        Bucheron,
        Mineur,
        Cueilleur,
        Macon,
        Vagabond
    }
    public Jobs job;
    public int age;
    public bool isTired;
    public bool isHungry;
    public bool isWorking;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
