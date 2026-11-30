using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public enum GameMode { Survival, Endless }
    public enum GameState { StartMenu, Playing, Victory, Defeat }

    [Header("Mode Configuration")]
    public GameMode currentMode = GameMode.Survival;
    public float survivalDuration = 60f; 

    [Header("Player References")]
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;

    // Current runtime state
    public GameState CurrentState { get; private set; } = GameState.StartMenu;
    public float CurrentTimer { get; private set; }
    public int KillCount { get; private set; }

    public event Action<float> OnTimerUpdated;
    public event Action<int> OnKillCountUpdated;
    public event Action<GameState> OnGameStateChanged;

    void Start()
    {
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerHealth != null)
        {
            playerHealth.OnDeath += HandlePlayerDeath;
        }

        CurrentState = GameState.StartMenu;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void StartMode(GameMode mode)
    {
        currentMode = mode;
        CurrentState = GameState.Playing;
        KillCount = 0;

        // Reset player HP and arena position for fresh start / replay
        if (playerHealth != null) playerHealth.ResetHealth();
        if (playerMovement != null) playerMovement.ResetPlayer();

        // Survival counts down from survivalDuration; Endless counts up from 0s
        CurrentTimer = (currentMode == GameMode.Survival) ? survivalDuration : 0f;

        OnTimerUpdated?.Invoke(CurrentTimer);
        OnKillCountUpdated?.Invoke(KillCount);
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void Replay()
    {
        StartMode(currentMode);
    }

    public void SwitchMode()
    {
        GameMode nextMode = (currentMode == GameMode.Survival) ? GameMode.Endless : GameMode.Survival;
        StartMode(nextMode);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Update()
    {
        if (CurrentState != GameState.Playing) return;

        if (currentMode == GameMode.Survival)
        {
            CurrentTimer -= Time.deltaTime;
            if (CurrentTimer <= 0f)
            {
                CurrentTimer = 0f;
                OnTimerUpdated?.Invoke(CurrentTimer);
                EndGame(true);
                return;
            }
        }
        else // Endless Mode
        {
            CurrentTimer += Time.deltaTime;
        }

        OnTimerUpdated?.Invoke(CurrentTimer);
    }

    private void HandlePlayerDeath()
    {
        EndGame(false); 
    }

    public void RegisterEnemyKill()
    {
        if (CurrentState != GameState.Playing) return;
        KillCount++;
        OnKillCountUpdated?.Invoke(KillCount);
    }

    public void EndGame(bool playerWon)
    {
        if (CurrentState != GameState.Playing) return;
        CurrentState = playerWon ? GameState.Victory : GameState.Defeat;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath -= HandlePlayerDeath;
        }
    }
}
