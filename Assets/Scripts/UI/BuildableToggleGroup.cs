using UnityEngine;
using UnityEngine.UI;

public class BuildableToggleGroup : MonoBehaviour
{
    ToggleGroup toggleGroup;

    private void Awake()
    {
        toggleGroup = GetComponent<ToggleGroup>();
    }
}
