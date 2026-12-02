using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Renderer renderer;
    void Awake()
    {
        Debug.Log(renderer.bounds.size.x);

    }

    // Update is called once per frame
    void Update()
    {

    }
}