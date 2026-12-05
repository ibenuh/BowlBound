using System;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance { get; private set; }

    public int CurrentStageNumber { get; private set; } = 1;
    public string CurrentStageName { get; private set; } = "Stage 1: The Beginning";
    public bool IsGameCompleted { get; private set; } = false;

    // Events for UI (Rasya) to display stage banners or victory screen
    public event Action<int, string> OnStageChanged;
    public event Action OnGameCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void EnterStage(int stageNumber, string stageName)
    {
        if (IsGameCompleted) return;
        if (stageNumber <= CurrentStageNumber) return; // Prevent going backwards

        CurrentStageNumber = stageNumber;
        CurrentStageName = stageName;

        Debug.Log($"[StageManager] Entered Stage {CurrentStageNumber}: {CurrentStageName}");
        OnStageChanged?.Invoke(CurrentStageNumber, CurrentStageName);
    }

    public void CompleteGame()
    {
        if (IsGameCompleted) return;

        IsGameCompleted = true;
        Debug.Log("[StageManager] Game Completed! Player finished Stage 5.");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetGameState(GameState.Paused);
        }

        OnGameCompleted?.Invoke();
    }
}