using TMPro;
using UnityEngine;

public class HintSystem : MonoBehaviour
{
    public TextMeshProUGUI hintText;

    private int hintNumber = 0;

    public void ShowHint()
    {
        hintNumber++;

        if (hintNumber == 1)
        {
            hintText.text = "Look carefully at the bookshelf.";
        }
        else if (hintNumber == 2)
        {
            hintText.text = "Try interacting with the Magic Book.";
        }
    }
}