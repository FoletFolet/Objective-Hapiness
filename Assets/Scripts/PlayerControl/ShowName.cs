using TMPro;
using UnityEngine;

public class ShowName : MonoBehaviour
{
    private BunnyScript bunnyScript;
    [SerializeField] private TextMeshPro nameText;

    private void Awake()
    {
        bunnyScript = GetComponent<BunnyScript>();
        nameText.gameObject.SetActive(false);
    }

    public void setText()
    {
        if (bunnyScript == null) bunnyScript = GetComponent<BunnyScript>();
        nameText.text = bunnyScript.bunnyName;
    }

    private void OnMouseEnter()
    {
        nameText.gameObject.SetActive(true);
    }

    private void OnMouseExit()
    {
        nameText.gameObject.SetActive(false);
    }

}
