using System;
using _Scripts;
using UnityEngine;
using Random = UnityEngine.Random;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] AudioClip[] refilledPissClips;
    [SerializeField] AudioClip[] emptyPissClips;
    [SerializeField] AudioClip[] midPissClips;
    [SerializeField] AudioClip[] endingClips;
    [SerializeField] AudioClip[] victimClips;
    [SerializeField] AudioClip pissClip;
    [SerializeField] AudioClip introClip;
    [SerializeField] AudioClip clickClip;
    [SerializeField] AudioClip grabClip;
    
    [Header("Audio Sources")]
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource playerSource;
    [SerializeField] AudioSource pissSource;
    [SerializeField] AudioSource victimSource;
    
    GameState _currentGameState = GameState.GameLaunch;
    DateTime _lastPissSfxPlayedAt;

    void Start()
    {
        pissSource.clip = pissClip;
        _lastPissSfxPlayedAt = DateTime.Now;
        PlayIntroSound();
    }


    void Update()
    {
        HandleRandomPissSounds();
    }

    void OnEnable()
    {
        GameManager.GameStateChanged += HandleGameStateChange;
        PissHandler.PissFilled += HandlePissFilled;
        PissHandler.PissEmptied += HandlePissEmpty;
        CanvasController.clickEvent += HandleClick;
        EnemyLogic.BuildingDestroyed += HandleVictimDeath;
    }
    void OnDisable()
    {
        GameManager.GameStateChanged -= HandleGameStateChange;
        PissHandler.PissFilled -= HandlePissFilled;
        PissHandler.PissEmptied -= HandlePissEmpty;
        CanvasController.clickEvent -= HandleClick;
        EnemyLogic.BuildingDestroyed -= HandleVictimDeath;
    }

    void HandleVictimDeath(int h, int i)
    {
        victimSource.clip = victimClips[Random.Range(0, victimClips.Length)];
        victimSource.Play();
    }

    void HandleClick()
    {
        sfxSource.clip = clickClip;
        sfxSource.Play();
    }

    void HandleRandomPissSounds()
    {
        if ((DateTime.Now - _lastPissSfxPlayedAt).TotalSeconds < 8) return;
        if (_currentGameState != GameState.Gameplay) return;
        if (Random.Range(0, 100) > 20) return;
        if (!pissSource.isPlaying) return;
        if (playerSource.isPlaying) return;
        
        _lastPissSfxPlayedAt = DateTime.Now;
        playerSource.clip = midPissClips[Random.Range(0, midPissClips.Length)];
        playerSource.Play();
    }

    void HandlePissEmpty()
    {
        StopPissSound();
        PlayRandomEmptyClip();
    }

    void HandlePissFilled()
    {
        StartPissSound();
        PlayRandomFilledClip();
        sfxSource.clip = grabClip;
        sfxSource.Play();
    }

    void PlayRandomFilledClip()
    {
        playerSource.clip = refilledPissClips[Random.Range(0, refilledPissClips.Length)];
        playerSource.Play();
    }

    void PlayRandomEmptyClip()
    {
        playerSource.clip = emptyPissClips[Random.Range(0, emptyPissClips.Length)];
        playerSource.Play();
    }

    void StartPissSound()
    {
        pissSource.Play();
    }

    void StopPissSound()
    {
        pissSource.Stop();
    }

    void PlayIntroSound()
    {
        playerSource.clip = introClip;
        playerSource.Play();
    }
    
    void PlayEndingSound()
    {
        playerSource.clip = endingClips[Random.Range(0, endingClips.Length)];
        playerSource.Play();
    }
    
    void HandleGameStateChange(GameState gameState)
    {
        if (_currentGameState == gameState) return;
        
        _currentGameState = gameState;
        switch (gameState)
        {
            case GameState.GameLaunch:
                PlayIntroSound();
                StopPissSound();
                break;
            case GameState.Gameplay:
                StartPissSound();
                break;
            case GameState.GameOver:
                StopPissSound();
                PlayEndingSound();
                break;
        }
    }
}
