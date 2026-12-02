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
        job = (Jobs)Random.Range(0, 5);
        GetComponent<BunnyAppearance>().ChangeJob((int)job);
    }
}
