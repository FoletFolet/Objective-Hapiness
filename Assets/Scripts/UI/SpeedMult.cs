using UnityEngine;
using UnityEngine.UI;

public class SpeedMult : MonoBehaviour
{
    public int speedMult;
    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(Toggle);
    }
    private void Toggle(bool isCheck)
    {
        if (isCheck) BoucleGameplay.setSpeedMult(speedMult);
    }

}
