using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static bool GameIsPaused;
    public GameObject PauseMenuUI;
   

    void Update()
    {
        //Checkt of de game is gepauzeerd of niet en voert daarmee de juiste functie uit
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused == false)
            {
                PauseGame();
            }
            else
            {
                ResumeGame();
            }
        }
   
    }
    
    //Pauzeerd het spel
    public void PauseGame()
    {
        PauseMenuUI.SetActive(true);
        GameIsPaused = true;
        Time.timeScale = 0f;
        Debug.Log("Game is Paused");
    }

    //Hervat het spel
    public void ResumeGame()
    {
        PauseMenuUI.SetActive(false);
        GameIsPaused = false;
        Time.timeScale = 1f;
        Debug.Log("Game is Resumed");
    }

    //Keert terug naar het titelscherm
    public void OnQuitToMenuButton()
    {
        ResumeGame();
        SceneManager.LoadScene(0);
    }
}
