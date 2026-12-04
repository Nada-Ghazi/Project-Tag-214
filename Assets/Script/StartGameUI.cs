using UnityEngine;

public class StartGameUI : MonoBehaviour
{
    public GameObject startCanvas;

    public void StartGame()
    {
        Debug.Log("START BUTTON WORKS");
        startCanvas.SetActive(false);
    }
}

