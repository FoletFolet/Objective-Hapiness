using UnityEngine;
using UnityEngine.UI;

public class BuildableToggle : MonoBehaviour
{
    public enum buildables
    {
        House,
        School,
        Farm,
        Library,
        Museum
    }

    public buildables buildable;
    GameObject Pointer;
    
    Toggle toggle;
    void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(checkIfOn); 
    }

    private void checkIfOn(bool value)
    {
        if (value)
        {
            Pointer.GetComponent<BuildablePointer>().UpdateImage(buildable.ToString());
        }
    }
}
