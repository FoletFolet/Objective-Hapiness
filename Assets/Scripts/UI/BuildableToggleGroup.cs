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

    public void setOff()
    {
        Toggle activeToggle = toggleGroup.ActiveToggles().FirstOrDefault();
        BuildableToggle buildableToggle = activeToggle.GetComponent<BuildableToggle>();
        activeToggle.isOn = false;
        buildableToggle.UseRessources();
    }
}
