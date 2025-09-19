using System;
using System.Collections;
using _Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Defaults")]
    [SerializeField] int instructionsTime = 5;
    [SerializeField] int defaultGameTime = 15;
    
    int _instructionsTimeRemaining;
    int _currentScore;
    int _gameTimeRemaining;
    DateTime _startTimestamp; // TODO: Use this to calculate total time spent in game!
    
    public static event Action<int> InstructionsTimeChanged;
    public static event Action<int> GameScoreChanged;
    public static event Action<int> GameTimeChanged;
    public static event Action<int, int> GameOverScoreSubmission;
    public static event Action<int> GameTimeAdded;

    public static event Action<GameState> GameStateChanged;
    
    void Start()
    {
        InitializeData();
        StartInstructions();
    }
    
    void InitializeData()
    {
        _currentScore = 0;
        _gameTimeRemaining = defaultGameTime;
        _instructionsTimeRemaining = instructionsTime;
    }

    void StartInstructions()
    {
        Time.timeScale = 1f;       
        GameStateChanged?.Invoke(GameState.GameLaunch);
        InstructionsTimeChanged?.Invoke(_instructionsTimeRemaining);
        StartCoroutine(InstructionsTimer());
    }

    void StartGame()
    {
        GameStateChanged?.Invoke(GameState.Gameplay);
        GameTimeChanged?.Invoke(_gameTimeRemaining);
        GameScoreChanged?.Invoke(_currentScore);
        StartCoroutine(GameplayTimer());     
        _startTimestamp = DateTime.Now;      
    }

    void EndGame()
    {
        Time.timeScale = 0f;
        GameStateChanged?.Invoke(GameState.GameOver);
        GameOverScoreSubmission?.Invoke(_currentScore, (int) (DateTime.Now - _startTimestamp).TotalSeconds);;
    }
    
    void HandleNewScore(int scoreValue, int timeValue)
    {
        _currentScore += scoreValue;
        AddTime(timeValue);
        GameScoreChanged?.Invoke(_currentScore);
        GameTimeChanged?.Invoke(_gameTimeRemaining);
    }

    void AddTime(int timeValue)
    {
        _gameTimeRemaining += timeValue;
        GameTimeAdded?.Invoke(timeValue);
    }

    void OnEnable()
    {
        EnemyLogic.BuildingDestroyed += HandleNewScore;
        CanvasController.RestartButtonClicked += RestartGame;
        CanvasController.QuitButtonClicked += QuitGame;
        CanvasController.MenuButtonClicked += SwitchToMenu;
        CanvasController.PlayButtonClicked += HandlePlayButtonClicked;
    }
    void OnDisable()
    {
        EnemyLogic.BuildingDestroyed -= HandleNewScore;
        CanvasController.RestartButtonClicked -= RestartGame;
        CanvasController.QuitButtonClicked -= QuitGame;
        CanvasController.MenuButtonClicked -= SwitchToMenu;   
        CanvasController.PlayButtonClicked -= HandlePlayButtonClicked;
    }

    void HandlePlayButtonClicked()
    {
        StartGame(); 
    }

    IEnumerator GameplayTimer()
    {
        while (_gameTimeRemaining > 0)
        {
            yield return new WaitForSeconds(1);
            _gameTimeRemaining -= 1;
            GameTimeChanged?.Invoke(_gameTimeRemaining);       
        }
        EndGame();
    }

    IEnumerator InstructionsTimer()
    {
        while (_instructionsTimeRemaining > 0)
        {
            yield return new WaitForSeconds(1);
            _instructionsTimeRemaining -= 1;
            InstructionsTimeChanged?.Invoke(_instructionsTimeRemaining);       
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);       
    }
    
    void SwitchToMenu()
    {
        SceneManager.LoadScene("Menu Scene");       
    }

    void QuitGame()
    {
        Application.Quit();
    }
}
