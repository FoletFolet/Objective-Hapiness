using UnityEngine;
using UnityEngine.UI;

public class ToggleSpeedMult : MonoBehaviour
{
    private ToggleGroup toggleGroup;
    void Start()
    {
        toggleGroup = GetComponent<ToggleGroup>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!toggleGroup.AnyTogglesOn())
        {
            BoucleGameplay.setSpeedMult(1);
        }
    }
}
