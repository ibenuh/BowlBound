using System;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelCompletionManager : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private int totalFoodBowls = 2;
    [SerializeField] private string nextLevelScene = "Level_02";
    [SerializeField] private string mainMenuScene = "MainMenu";

    [Header("UI Panel")]
    [SerializeField] private GameObject levelCompletePanel;

    [SerializeField] private int currentLevelNumber = 1;
    [SerializeField] private InGameHUD inGameHUD;

    // Event untuk animasi DOTween nanti
    public event Action OnLevelCompleted;

    private int usedFoodBowls;
    private bool levelCompleted;

    private void Start()
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }

        if (inGameHUD != null)
            inGameHUD.UpdateCheckpointProgress(usedFoodBowls, totalFoodBowls);
    }

    public void RegisterBowlUsed()
    {
        if (levelCompleted)
            return;

        usedFoodBowls++;
        Debug.Log($"Food Bowls used: {usedFoodBowls}/{totalFoodBowls}");
        if (inGameHUD != null)
            inGameHUD.UpdateCheckpointProgress(usedFoodBowls, totalFoodBowls);

        if (usedFoodBowls >= totalFoodBowls)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        levelCompleted = true;
        Debug.Log($"{SceneManager.GetActiveScene().name} COMPLETE! CurrentLevelNumber = {currentLevelNumber}");
        MainMenuManager.UnlockNextLevel(currentLevelNumber + 1);
        Debug.Log($"[LevelCompletion] Menyimpan unlock level: {currentLevelNumber + 1}");
        // Pause game saat panel muncul
        if (GameManager.Instance != null)
            GameManager.Instance.SetGameState(GameState.Paused);
        else
            Time.timeScale = 0f;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        OnLevelCompleted?.Invoke();
    }

    // --- Hubungkan ke OnClick() Button di Unity ---

   public void GoToNextStage()
    {
        if (string.IsNullOrEmpty(nextLevelScene))
        {
            Debug.LogWarning("[LevelCompletionManager] Next Level Scene belum diisi!");
            return;
        }

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextLevelScene);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextLevelScene);
        }
    }

    public void GoToMainMenu()
    {
        if (string.IsNullOrEmpty(mainMenuScene))
        {
            Debug.LogWarning("[LevelCompletionManager] Main Menu Scene belum diisi!");
            return;
        }

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(mainMenuScene);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuScene);
        }
    }

    public void RetryLevel()
{
    string currentScene = SceneManager.GetActiveScene().name;

    if (SceneTransitionManager.Instance != null)
    {
        SceneTransitionManager.Instance.TransitionToScene(currentScene);
    }
    else
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(currentScene);
    }
}
    
}