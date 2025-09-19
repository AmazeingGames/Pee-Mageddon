using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
        public void StartGame()
        {
                SceneManager.LoadScene("Game Scene");
        }
        
        public void QuitGame()
        {
                Application.Quit();
        }
}