
using UnityEngine;

public class FoodBowlCheckpoint : MonoBehaviour
{
    private bool checkpointUsed;
    private AbilitySacrificeManager abilityManager;
    private LevelCompletionManager levelManager;

    private void Awake()
    {
        abilityManager =
            FindFirstObjectByType<AbilitySacrificeManager>();

        levelManager =
            FindFirstObjectByType<LevelCompletionManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (checkpointUsed || !other.CompareTag("Player"))
            return;

        if (abilityManager == null)
        {
            Debug.LogError("AbilitySacrificeManager not found!");
            return;
        }

        abilityManager.OpenSelection(this);
    }

    public void MarkUsed()
    {
        if (checkpointUsed)
            return;

        checkpointUsed = true;

        GameManager.Instance?.SetCheckpoint(transform.position);

        if (levelManager != null)
        {
            levelManager.RegisterBowlUsed();
        }
        else
        {
            Debug.LogError("LevelCompletionManager not found!");
            return;
        }

        gameObject.SetActive(false);
    }
}
