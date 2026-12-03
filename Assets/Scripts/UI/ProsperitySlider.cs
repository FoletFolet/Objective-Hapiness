using UnityEngine;
using UnityEngine.UI;

public class ProsperitySlider : MonoBehaviour
{
    private Slider slider;
    void Start()
    {
        slider = GetComponent<Slider>();
    }
    public void setValue()
    {
        slider.value = Ressources.prosperity;
    }
}
