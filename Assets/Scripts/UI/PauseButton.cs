using UnityEngine;
using UnityEngine.UI;

public class PauseButton : MonoBehaviour
{
    private Toggle toggle;
    public ToggleGroup toggleGroup;
    private GameObject pause;
    private GameObject play;


    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(Toggle);
        pause = transform.Find("Pause").gameObject;
        play = transform.Find("Play").gameObject;
    }

    private void Start()
    {
        pause.SetActive(false);
    }
    private void Toggle(bool isCheck)
    {
        if (isCheck)
        {
            BoucleGameplay.setSpeedMult(0);
            BoucleGameplay.pauseGame(true);
            transform.Find("Background").GetComponent<Image>().color = Color.orange;
            pause.SetActive(true);
            play.SetActive(false    );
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
            pause.SetActive(false);
            play.SetActive(true);
        }
    }

}
