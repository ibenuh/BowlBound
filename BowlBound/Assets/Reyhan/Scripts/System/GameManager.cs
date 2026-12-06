using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public Vector3 CurrentCheckpointPosition { get; private set; }
    public bool HasCheckpoint { get; private set; } = false;

    // Event for UI (Pause Menu / Food Bowl UI) to react to state changes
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

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Toggle Pause with Escape (only when Playing or Paused, not during SacrificeSelection)
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        // Quick Restart with R key (helpful if player gets softlocked)
        if (CurrentState == GameState.Playing && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartLevel();
        }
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

    public void RespawnPlayer(GameObject player)
    {
        if (!HasCheckpoint)
        {
            Debug.LogWarning("[GameManager] No checkpoint saved yet! Restarting level instead.");
            RestartLevel();
            return;
        }

        player.transform.position = CurrentCheckpointPosition;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log($"[GameManager] Player respawned at checkpoint: {CurrentCheckpointPosition}");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}