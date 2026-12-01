using UnityEngine;

public class InputManager : MonoBehaviour
{
    public Camera camera;
    public LayerMask calquesAutorises;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector3 GetMousePos()
    {
        Vector3 pos = Vector3.zero;
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = camera.nearClipPlane;
        Ray ray = camera.ScreenPointToRay(mousePos);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit,99999, calquesAutorises))
        {
            pos = hit.point;
        }
        return pos;
    }
}
