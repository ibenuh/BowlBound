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
    }

    public void RegisterBowlUsed()
    {
        if (levelCompleted)
            return;

        usedFoodBowls++;
        Debug.Log($"Food Bowls used: {usedFoodBowls}/{totalFoodBowls}");

        if (usedFoodBowls >= totalFoodBowls)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        levelCompleted = true;
        Debug.Log($"{SceneManager.GetActiveScene().name} COMPLETE!");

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
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nextLevelScene))
        {
            SceneManager.LoadScene(nextLevelScene);
        }
        else
        {
            Debug.LogWarning("[LevelCompletionManager] Next Level Scene belum diisi!");
        }
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(mainMenuScene))
        {
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            Debug.LogWarning("[LevelCompletionManager] Main Menu Scene belum diisi!");
        }
    }
}