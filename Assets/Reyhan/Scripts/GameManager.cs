using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public Vector3 CurrentCheckpointPosition { get; private set; }
    public bool HasCheckpoint { get; private set; } = false;

    // Event for UI (Pause Menu / Food Bowl UI) and Player to react to state changes
    public event Action<GameState> OnGameStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetGameState(GameState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;

        // Freeze physics and movement when paused or choosing a sacrifice
        Time.timeScale = (newState == GameState.Playing) ? 1f : 0f;

        Debug.Log($"[GameManager] State changed to: {CurrentState} | TimeScale: {Time.timeScale}");
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void TogglePause()
    {
        if (CurrentState == GameState.Playing)
        {
            SetGameState(GameState.Paused);
        }
        else if (CurrentState == GameState.Paused)
        {
            SetGameState(GameState.Playing);
        }
    }

    public void SetCheckpoint(Vector3 position)
    {
        CurrentCheckpointPosition = position;
        HasCheckpoint = true;
        Debug.Log($"[GameManager] Checkpoint saved at: {position}");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // --- Context Menu helpers for testing in Inspector ---
    [ContextMenu("Test: Pause Game")]
    private void TestPause() => TogglePause();

    [ContextMenu("Test: Open Sacrifice State")]
    private void TestSacrificeState() => SetGameState(GameState.SacrificeSelection);

    [ContextMenu("Test: Resume Playing")]
    private void TestResume() => SetGameState(GameState.Playing);
}