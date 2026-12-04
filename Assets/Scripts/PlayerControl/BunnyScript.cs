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
    public string bunnyName;
    public Jobs job;
    public string futureJob;
    public int age;
    public int ageDeath;
    public bool isTired;
    public bool isHungry;
    public bool isWorking;
    public bool isStudying;

    void Start()
    {
        //job = (Jobs)Random.Range(0, 5);
        GetComponent<BunnyAppearance>().ChangeJob((int)job);
    }
}
