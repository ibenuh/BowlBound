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

    private void Update()
    {
        // Listen for Escape key to toggle Pause Menu (ignored during SacrificeSelection)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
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

    // Called by KillZone when the player falls out of bounds
    public void RespawnPlayer(GameObject player)
    {
        if (!HasCheckpoint)
        {
            Debug.LogWarning("[GameManager] No checkpoint saved yet! Restarting level instead.");
            RestartLevel();
            return;
        }

        player.transform.position = CurrentCheckpointPosition;

        // Reset falling momentum so player doesn't keep falling fast after respawn
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log($"[GameManager] Player respawned at checkpoint: {CurrentCheckpointPosition}");
    }

    // One-door function for UI "Sacrifice" confirmation button
    public void ConfirmSacrifice(AbilityType abilityToSacrifice)
    {
        if (CurrentState != GameState.SacrificeSelection) return;

        if (AbilityManager.Instance != null)
        {
            AbilityManager.Instance.SacrificeAbility(abilityToSacrifice);
        }

        // Automatically resume gameplay after sacrifice
        SetGameState(GameState.Playing);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // --- Context Menu helpers for testing in Inspector ---
    [ContextMenu("Test: Confirm Sacrifice (Claw)")]
    private void TestConfirmSacrifice() => ConfirmSacrifice(AbilityType.Claw);
}