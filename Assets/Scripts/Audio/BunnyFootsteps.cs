using UnityEngine;

public class BunnyFootsteps : MonoBehaviour
{
    AudioSource footsteps;
    Vector3 lastPosition;

    void Start()
    {
        footsteps = GetComponent<AudioSource>();
        lastPosition = transform.position;
    }

    void Update()
    {
        //Vérifie si le lapin bouge
        bool isMoving = Vector3.Distance(transform.position, lastPosition) > 0.001f;
        lastPosition = transform.position;

        //Bouge > lance l'audio
        if (isMoving && !footsteps.isPlaying)
        {
            footsteps.Play();
        }
        //Arrête de bouger > stop l'audio
        else if (!isMoving && footsteps.isPlaying)
        {
            footsteps.Stop();
        }
    }
}