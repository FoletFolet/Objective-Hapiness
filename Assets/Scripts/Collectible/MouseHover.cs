using System;
using UnityEngine;
public class MouseHover : MonoBehaviour
{
    SpriteRenderer SpriteRenderer;
    [SerializeField] private float baseScale;
    [SerializeField] private float hoverScale;

    private void Awake()
    {
        SpriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnMouseEnter()
    {
        SpriteRenderer.color = Color.yellow;
        transform.localScale = new Vector3(hoverScale, 1, hoverScale);
    }

    private void OnMouseExit()
    {
        SpriteRenderer.color = Color.white;
        transform.localScale = new Vector3(baseScale, 1, baseScale);
    }
}
