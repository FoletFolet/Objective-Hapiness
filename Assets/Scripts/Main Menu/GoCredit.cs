using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GoCredit : MonoBehaviour
{
    Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Play);
    }

    private void Play()
    {
        SceneManager.LoadScene("Credits");
    }
}
