using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GoToMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(goToMenu);
    }

    // Update is called once per frame
    private void goToMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
