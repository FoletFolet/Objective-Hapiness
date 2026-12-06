using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GoMenu : MonoBehaviour
{
    Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Play);
    }

    private void Play()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
