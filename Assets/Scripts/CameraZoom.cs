using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    public float zoom;
    [SerializeField] private float zoomMultiplier = 4f;
    [SerializeField] private float minZoom;
    [SerializeField] private float maxZoom;
    [SerializeField] private float velocity;
    [SerializeField] private float smoothTime = 0.02f;

    [SerializeField] private Camera cam;

    private void Start()
    {
        zoom = cam.fieldOfView;
    }

    private void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        zoom -= scroll * zoomMultiplier;
        zoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, zoom, ref velocity, smoothTime);
    }
}