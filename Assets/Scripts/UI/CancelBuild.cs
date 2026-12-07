using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CancelBuild : MonoBehaviour
{
    GameObject pointer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointer = GameObject.Find("Pointer");
        gameObject.SetActive(false);
        Button button = GetComponent<Button>();
        button.onClick.AddListener(cancelBuild);
    }

    private void cancelBuild()
    {
        Destroy(pointer.GetComponentInChildren<Construction>().gameObject);
        ToggleGroup toggleGroup = GameObject.Find("BuildabeToggleGroup").GetComponent<ToggleGroup>();
        toggleGroup.ActiveToggles().FirstOrDefault().isOn = false;
    }
}
