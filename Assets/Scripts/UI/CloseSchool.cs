using UnityEngine;
using UnityEngine.UI;

public class CloseSchool : MonoBehaviour
{
    private Button button;
    private GameObject panel;
    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Close);

        panel = GameObject.Find("Panel_School");
    }

    private void Close()
    {
        panel.SetActive(false);
    }
}
