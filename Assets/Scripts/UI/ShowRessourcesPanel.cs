using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;

public class ShowRessourcesPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject panel;
    public List<ShowRessourcesText> texts;

    private void Start()
    {
        texts = FindObjectsByType<ShowRessourcesText>(FindObjectsInactive.Include).ToList();
        panel.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        foreach (ShowRessourcesText s in texts ) s.UpdateText();
        panel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        panel.SetActive(false);
    }

}
