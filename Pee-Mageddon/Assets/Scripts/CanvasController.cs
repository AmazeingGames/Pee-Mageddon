using System;
using System.Collections;
using System.Collections.Generic;
using _Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class CanvasController : MonoBehaviour
{
    [Header("Instructions Panel")]
    [SerializeField] GameObject gameLaunchPanel;
    [SerializeField] TextMeshProUGUI instructionsTimerText;
    [SerializeField] Button playButton;
    [Header("Gameplay Panel")]
    [SerializeField] GameObject gamePlayPanel;
    [SerializeField] TextMeshProUGUI gameplayScoreText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] GameObject timeAdditionPrefab;
    [Space]
    [SerializeField] Slider pissSlider;
    [SerializeField] Image pissFillImage;
    [SerializeField] Color32 startingColor;
    [SerializeField] Color32 endingColor;
    [SerializeField] TextMeshProUGUI pissText;
    [Space]
    [SerializeField] GameObject interactionsText;
    
    [Header("Game Over Panel")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TextMeshProUGUI gameOverScoreText;
    // [SerializeField] TextMeshProUGUI gameOverTimeText; // TODO: Add total time spent, maybe other stats!
    
    [FormerlySerializedAs("scoreManager")]
    [Header("References")]
    [SerializeField] GameManager gameManager;
    
    Dictionary<GameState, GameObject> _uiStatesToGameObjects = new Dictionary<GameState, GameObject>();
    
    public static event Action RestartButtonClicked;
    public static event Action QuitButtonClicked;
    public static event Action MenuButtonClicked;
    public static event Action PlayButtonClicked;
    public static event Action clickEvent;

    void Start()
    {
        _uiStatesToGameObjects.Add(GameState.GameLaunch, gameLaunchPanel);
        _uiStatesToGameObjects.Add(GameState.Gameplay, gamePlayPanel);
        _uiStatesToGameObjects.Add(GameState.GameOver, gameOverPanel);
        interactionsText.SetActive(false);
        playButton.interactable = false;
    }

    void OnEnable()
    {
        GameManager.GameScoreChanged += UpdateGameScoreText;
        GameManager.GameTimeChanged += UpdateGameTimeText;
        GameManager.InstructionsTimeChanged += UpdateInstructionsTimeText;
        GameManager.GameOverScoreSubmission += UpdateEndGameScoreText;
        GameManager.GameStateChanged += ChangeView;
        GameManager.GameTimeAdded += HandleAddTime;
        PissHandler.PissValueChanged += UpdatePissSlider;
        PissHandler.EnergyDrinkTargeted += UpdateEnergyDrinkTarget;
        FirstPersonController.EnergyDrinkDrank += HideInteractionText;
    }
    
    void OnDisable()
    {
        GameManager.GameScoreChanged -= UpdateGameScoreText;
        GameManager.GameTimeChanged -= UpdateGameTimeText;
        GameManager.InstructionsTimeChanged -= UpdateInstructionsTimeText;
        GameManager.GameOverScoreSubmission -= UpdateEndGameScoreText;
        GameManager.GameStateChanged -= ChangeView;
        GameManager.GameTimeAdded -= HandleAddTime;
        PissHandler.PissValueChanged -= UpdatePissSlider;
        PissHandler.EnergyDrinkTargeted -= UpdateEnergyDrinkTarget;
        FirstPersonController.EnergyDrinkDrank -= HideInteractionText;
    }

    void HideInteractionText()
    {
        interactionsText.SetActive(false);
    } // as backup for edge cases where UpdateEnergyDrinkTarget fails to hide text
    
    void UpdateEnergyDrinkTarget(bool isTargeting, GameObject target)
    {
        interactionsText.SetActive(isTargeting);
    }

    void UpdatePissSlider(int maxPiss, int currentPiss)
    {
        var pissPercentage = (float)currentPiss / maxPiss;
        pissText.text = pissPercentage > 0 ? $"{Math.Round(pissPercentage * 100)}%" : "THIRSTY!";
        pissSlider.value = pissPercentage;
        Color32 currentColor = Color32.Lerp(endingColor, startingColor, pissSlider.value);
        pissFillImage.color = currentColor;       
    }
    
    void UpdateGameScoreText(int score)
    {
        gameplayScoreText.text = $"Score: {score}";       
    }

    void UpdateGameTimeText(int time)
    {
        timeText.text = $"Time: {time}s";       
    }

    void UpdateInstructionsTimeText(int time)
    {
        if (time == 0)
        {
            playButton.interactable = true;
            instructionsTimerText.text = "Start Pissin'";
            return;
        }
        instructionsTimerText.text = $"{time}s";
    }

    void UpdateEndGameScoreText(int score, int seconds)
    {
        gameOverScoreText.text = $"Final Score: {score}\nTime Spent: {seconds}s";       
    }

    void ChangeView(GameState state)
    {
        foreach (var view in _uiStatesToGameObjects)
        {
            view.Value.SetActive(view.Key == state);
        }
    }

    public void RestartGame()
    {
        clickEvent?.Invoke();
        RestartButtonClicked?.Invoke();       
    }
    public void QuitGame()
    {
        clickEvent?.Invoke();
        QuitButtonClicked?.Invoke();
    }
    
    public void SwitchToMenu()
    {
        clickEvent?.Invoke();
        MenuButtonClicked?.Invoke();
    }

    public void PlayButton()
    {
        clickEvent?.Invoke();
        PlayButtonClicked?.Invoke();       
    }

    void HandleAddTime(int timeAdded)
    {
        var timeAdditionObject = Instantiate(timeAdditionPrefab, gamePlayPanel.transform);
        var rectTransform = timeAdditionObject.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = new Vector2(35, -71);
        var timeAdditionText = timeAdditionObject.GetComponent<TextMeshProUGUI>();
        timeAdditionText.color = new Color(timeAdditionText.color.r, timeAdditionText.color.g, timeAdditionText.color.b, 0);
        timeAdditionText.text = $"+{timeAdded}s";
        timeAdditionText.color = new Color(timeAdditionText.color.r, timeAdditionText.color.g, timeAdditionText.color.b, 1);
        StartCoroutine(HandleAddTimeCoroutine(timeAdditionText, timeAdditionObject));       
    }

    IEnumerator HandleAddTimeCoroutine(TextMeshProUGUI text, GameObject timeAdditionObject)
    {
        while (text.color.a > 0)
        {
            yield return new WaitForFixedUpdate();
            text.color = new Color(text.color.r, text.color.g, text.color.b, text.color.a - 0.01f);
        }
    }
}