using UnityEngine;
using UnityEngine.UI;

public class PauseButton : MonoBehaviour
{
    private Toggle toggle;
    public ToggleGroup toggleGroup;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(Toggle);
    }
    private void Toggle(bool isCheck)
    {
        if (isCheck)
        {
            BoucleGameplay.setSpeedMult(0);
            BoucleGameplay.pauseGame(true);
            transform.Find("Background").GetComponent<Image>().color = Color.orange;
        }
        else
        {
            BoucleGameplay.pauseGame(false);
            Toggle activeToggle = toggleGroup.GetFirstActiveToggle();
            if (activeToggle != null)
            {
                SpeedMult speedMult = activeToggle.GetComponent<SpeedMult>();
                if (speedMult != null) BoucleGameplay.setSpeedMult(speedMult.speedMult);
            }
            transform.Find("Background").GetComponent<Image>().color = Color.white;
        }
    }

}
