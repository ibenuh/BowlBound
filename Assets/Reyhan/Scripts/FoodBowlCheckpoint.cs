using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FoodBowlCheckpoint : MonoBehaviour
{
    // Event for UI (Rasya) to open the "TIME TO EAT!" panel when any Food Bowl is touched
    public static event Action<FoodBowlCheckpoint> OnFoodBowlActivated;

    private bool isActivated = false;

    private void Reset()
    {
        // Automatically set Collider2D as Trigger when script is attached
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isActivated) return;

        // Only trigger when touched by the Player
        if (other.CompareTag("Player"))
        {
            ActivateFoodBowl();
        }
    }

    public void ActivateFoodBowl()
    {
        if (isActivated) return;

        isActivated = true;

        // 1. Save checkpoint position
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetCheckpoint(transform.position);
        }

        // 2. Check if player still has abilities to sacrifice
        if (AbilityManager.Instance != null && AbilityManager.Instance.GetAvailableAbilities().Count > 0)
        {
            GameManager.Instance.SetGameState(GameState.SacrificeSelection);
            Debug.Log($"[FoodBowl] Activated at {gameObject.name}. Waiting for player to sacrifice an ability.");
            
            // Notify UI to show sacrifice panel
            OnFoodBowlActivated?.Invoke(this);
        }
        else
        {
            Debug.Log($"[FoodBowl] Activated at {gameObject.name}, but no abilities left to sacrifice.");
        }
    }

    // Helper for testing without needing the Player object yet
    [ContextMenu("Test: Touch Food Bowl")]
    private void TestTouchFoodBowl()
    {
        ActivateFoodBowl();
    }
}