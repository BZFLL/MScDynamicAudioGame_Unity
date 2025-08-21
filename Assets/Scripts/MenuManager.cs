using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject startMenuPanel;
    
 

    public void StartGame()
    {

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }

        if (startMenuPanel != null)
        {
            startMenuPanel.SetActive(false);
        }
    }

    void Start()
    {

        if (startMenuPanel != null)
        {
            startMenuPanel.SetActive(true);
        }
    }
}
