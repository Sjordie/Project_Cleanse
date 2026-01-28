using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private SC_Boss boss;
    public static bool GameIsOver;
    public GameObject GameOverUI;
    [SerializeField] private GameObject winScreen;

    private void Start()
    {
        GameOverUI.SetActive(false);
        GameIsOver = false;
    }

    void Update()
    {
        if (GameIsOver == false)
        {
            if (playerController.currentHealth <= 0)
            {
                EndGameScreen();
            }

            if (boss.currentBossHealth <= 0)
            {
                WinGameScreen();
            }
        }
    }

    public void EndGameScreen()
    {
        GameOverUI.SetActive(true);
        GameIsOver = true;
    }

    public void WinGameScreen()
    {
        winScreen.SetActive(true);
        GameIsOver = true;
    }

    public void RetryGame()
    {
        SceneManager.LoadScene(2);  
    }

    public void QuitToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
