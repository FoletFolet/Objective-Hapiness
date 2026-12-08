using UnityEngine;
using UnityEngine.UI;

public class ClosePanelButton : MonoBehaviour
{
    void Start()
    {
        GameObject.Find("ClosePanelButton").GetComponent<Button>().onClick.AddListener(Close);
    }

    // Update is called once per frame
    void Close()
    {
        gameObject.SetActive(false);
        BoucleGameplay.setSpeedMult(1);
    }
}
