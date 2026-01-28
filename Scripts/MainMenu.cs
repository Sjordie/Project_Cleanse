using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    //Start het spel
    public void OnPlayButton()
    {
        SceneManager.LoadScene(2);
    }

    //Sluit de game af
    public void OnQuitButton()
    {
        Debug.Log("Game is closed");
        Application.Quit();
    }

    //Toont de credits
    public void OnCreditsButton()
    {
        SceneManager.LoadScene(1);
    }
}
