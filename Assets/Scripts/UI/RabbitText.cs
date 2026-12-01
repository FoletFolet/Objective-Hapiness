using TMPro;
using UnityEngine;

public class RabbitText : MonoBehaviour
{
    public TMP_Text text;
    void Start()
    {
        text = GetComponent<TMP_Text>();
        UpdateText(GameObject.FindGameObjectsWithTag("Bunny").Length);
    }

    public void UpdateText(int rabbits)
    {
        text.text = rabbits.ToString();
    }
}
