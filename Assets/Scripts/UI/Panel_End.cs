using TMPro;
using UnityEngine;

public class Panel_End : MonoBehaviour
{
    [SerializeField] private TMP_Text Victory;
    [SerializeField] private TMP_Text Desc;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void setText(bool win)
    {
        if (win)
        {
            Victory.text = "Gagné";
            Desc.text = "100% de prospérité !\r\nBravo ! Tu es le meilleur Roi lapin de tous les temps.\r\nTu as réussi à fonder un véritable royaume des lapins !";
        }
        else
        {
            Victory.text = "Perdu";
            Desc.text = "Espèce de souverain incapable !\r\nTous tes sujets sont morts de faim, et tu ne pourras pas échapper à ton destin de finir dans nos assiettes.\r\nMiam, la blanquette de lapin, c’est trop bon !";
        }
    }
}
