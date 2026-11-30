using UnityEngine;
using TMPro;

public class MatchHUD : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    
    [Header("UI Panels")]
    public GameObject startMenuPanel;
    public GameObject gameplayHUDPanel;
    public GameObject defeatPanel;
    public GameObject victoryPanel;

    [Header("Top HUD")]
    public TMP_Text timerText;
    public TMP_Text killCountText;

    [Header("End Screen Labels")]
    public TMP_Text defeatStatsText;
    public TMP_Text victoryStatsText;
    public TMP_Text defeatSwitchButtonText;
    public TMP_Text victorySwitchButtonText;

    void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (gameManager != null)
        {
            gameManager.OnTimerUpdated += UpdateTimerUI;
            gameManager.OnKillCountUpdated += UpdateKillsUI;
            gameManager.OnGameStateChanged += HandleGameStateChanged;

            // Sync initial state on frame 1
            UpdateTimerUI(gameManager.CurrentTimer);
            UpdateKillsUI(gameManager.KillCount);
            HandleGameStateChanged(gameManager.CurrentState);
        }
    }

    private void UpdateTimerUI(float timeSeconds)
    {
        if (timerText == null || gameManager == null) return;

        int minutes = Mathf.FloorToInt(timeSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeSeconds % 60f);
        string modeHeader = (gameManager.currentMode == GameManager.GameMode.Survival) ? "SURVIVAL" : "ENDLESS";
        // Unified timer display for both Survival (countdown) and Endless (count-up)
        timerText.text = $"<size=55%><color=#D0D0D0>{modeHeader}</color></size>\n{minutes:00}:{seconds:00}";
    }

    private void UpdateKillsUI(int kills)
    {
        if (killCountText != null)
        {
            killCountText.text = $"Kills: {kills}";
        }
    }

    private void HandleGameStateChanged(GameManager.GameState state)
    {
        if (startMenuPanel != null) startMenuPanel.SetActive(state == GameManager.GameState.StartMenu);
        if (gameplayHUDPanel != null) gameplayHUDPanel.SetActive(state == GameManager.GameState.Playing);
        if (defeatPanel != null) defeatPanel.SetActive(state == GameManager.GameState.Defeat);
        if (victoryPanel != null) victoryPanel.SetActive(state == GameManager.GameState.Victory);

        string otherModeLabel = (gameManager.currentMode == GameManager.GameMode.Survival) ? "ENDLESS MODE" : "SURVIVAL MODE";
        if (state == GameManager.GameState.Defeat)
        {  
            if (defeatStatsText != null)
            {
                int minutes = Mathf.FloorToInt(gameManager.CurrentTimer / 60f);
                int seconds = Mathf.FloorToInt(gameManager.CurrentTimer % 60f);
                defeatStatsText.text = $"Mode: {gameManager.currentMode}  |  Time: {minutes:00}:{seconds:00}  |  Kills: {gameManager.KillCount}";
            }
            if (defeatSwitchButtonText != null)
            {
                defeatSwitchButtonText.text = otherModeLabel;
            }
        }
        else if (state == GameManager.GameState.Victory)
        {
            if (victoryStatsText != null)
            {
                victoryStatsText.text = $"Survival Complete!  |  Kills: {gameManager.KillCount}";
            }
            if (victorySwitchButtonText != null)
            {
                victorySwitchButtonText.text = otherModeLabel;
            }
        }
    }

    public void OnSelectSurvivalMode()
    {
        if (gameManager != null)
        {
            gameManager.StartMode(GameManager.GameMode.Survival);
        }
    }

    public void OnSelectEndlessMode()
    {
        if (gameManager != null)
        {
            gameManager.StartMode(GameManager.GameMode.Endless);
        }
    }

    public void OnReplay()
    {
        if (gameManager != null) gameManager.Replay();
    }

    public void OnQuitGame()
    {
        if (gameManager != null) gameManager.QuitGame();
    }

    public void OnSwitchMode()
    {
        if (gameManager != null) gameManager.SwitchMode();
    }
    
    void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnTimerUpdated -= UpdateTimerUI;
            gameManager.OnKillCountUpdated -= UpdateKillsUI;
            gameManager.OnGameStateChanged -= HandleGameStateChanged;
        }
    }
}
