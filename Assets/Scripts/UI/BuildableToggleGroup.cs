using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class BuildableToggleGroup : MonoBehaviour
{
    ToggleGroup toggleGroup;

    private void Awake()
    {
        toggleGroup = GetComponent<ToggleGroup>();
    }

    //Désactive le toggle et utilise les ressources pour la construction
    public void setOff()
    {
        Toggle activeToggle = toggleGroup.ActiveToggles().FirstOrDefault();
        if (activeToggle != null )
        {
            BuildableToggle buildableToggle = activeToggle.GetComponent<BuildableToggle>();
            activeToggle.isOn = false;
            buildableToggle.UseRessources();
        }
    }
}
