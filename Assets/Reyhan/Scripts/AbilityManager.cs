using System;
using System.Collections.Generic;
using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    public static AbilityManager Instance { get; private set; }

    // Event for UI (Rasya) or Player (Gameplay) to listen when an ability is lost
    public event Action<AbilityType> OnAbilitySacrificed;

    // Tracks whether each ability is currently available (true) or sacrificed (false)
    private Dictionary<AbilityType, bool> abilityStates = new Dictionary<AbilityType, bool>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        InitializeAbilities();
    }

    public void InitializeAbilities()
    {
        abilityStates.Clear();
        foreach (AbilityType ability in Enum.GetValues(typeof(AbilityType)))
        {
            abilityStates[ability] = true; // All abilities start active
        }
    }

    public bool IsAbilityAvailable(AbilityType ability)
    {
        return abilityStates.TryGetValue(ability, out bool isAvailable) && isAvailable;
    }

    public List<AbilityType> GetAvailableAbilities()
    {
        List<AbilityType> available = new List<AbilityType>();
        foreach (var pair in abilityStates)
        {
            if (pair.Value)
            {
                available.Add(pair.Key);
            }
        }
        return available;
    }

    public void SacrificeAbility(AbilityType ability)
    {
        if (!IsAbilityAvailable(ability)) return;

        abilityStates[ability] = false;
        Debug.Log($"[AbilityManager] Ability sacrificed: {ability}");
        
        // Notify other systems (like HUD icons turning grey)
        OnAbilitySacrificed?.Invoke(ability);
    }

    // Temporary helper for testing directly from Unity Inspector
    [ContextMenu("Test Sacrifice DoubleJump")]
    private void TestSacrificeDoubleJump()
    {
        SacrificeAbility(AbilityType.DoubleJump);
    }
}