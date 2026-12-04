using UnityEngine;
using UnityEngine.UI;

public class ProsperitySlider : MonoBehaviour
{
    private Slider slider;
    [SerializeField] private GameObject HappyFace;
    [SerializeField] private GameObject NormalFace;
    void Start()
    {
        slider = GetComponent<Slider>();
        //Rendre les emotions du lapin visibles
        NormalFace.SetActive(false);
        HappyFace.SetActive(false);
    }
    public void setValue()
    {
        slider.value = Ressources.prosperity;

        if (Ressources.prosperity < 30)
        {
            NormalFace.SetActive(false);
            HappyFace.SetActive(false);
        }
        else if (Ressources.prosperity >= 30)
        {
            NormalFace.SetActive(true);
            HappyFace.SetActive(false);
        }
        else if (Ressources.prosperity >= 70)
        {
            NormalFace.SetActive(false);
            HappyFace.SetActive(true);
        }
    }
}
