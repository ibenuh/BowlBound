
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompletionManager : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private int totalFoodBowls = 2;
    [SerializeField] private string nextLevelScene = "Level_02";

    private int usedFoodBowls;
    private bool levelCompleted;

    public void RegisterBowlUsed()
    {
        if (levelCompleted)
            return;

        usedFoodBowls++;

        Debug.Log(
            "Food Bowls used: " +
            usedFoodBowls + "/" + totalFoodBowls
        );

        if (usedFoodBowls >= totalFoodBowls)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        levelCompleted = true;

        Debug.Log("LEVEL 1 COMPLETE!");

        SceneManager.LoadScene(nextLevelScene);
    }
}
