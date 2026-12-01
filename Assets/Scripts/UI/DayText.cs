using TMPro;
using UnityEngine;

public class DayText : MonoBehaviour
{
    private TMP_Text text;
    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    public void UpdateText()
    {
        text.text = "Jour " + BoucleGameplay.totalDayPassed;
    }
}
