using UnityEngine;
public class MouseHover : MonoBehaviour
{
    SpriteRenderer SpriteRenderer;

    private void Awake()
    {
        SpriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnMouseEnter()
    {
        SpriteRenderer.color = Color.yellow;
    }

    private void OnMouseExit()
    {
        SpriteRenderer.color = Color.white;
    }
}
