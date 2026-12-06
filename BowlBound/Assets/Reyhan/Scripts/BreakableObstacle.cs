using UnityEngine;

public class BreakableObstacle : MonoBehaviour, IClawable
{
    private bool isBroken = false;

    public void OnClawed()
    {
        if (isBroken) return;

        isBroken = true;
        Debug.Log($"[BreakableObstacle] {gameObject.name} was clawed and broken!");

        // Disable the obstacle so the path is open
        gameObject.SetActive(false);
    }

    [ContextMenu("Test: Claw Obstacle")]
    private void TestClaw()
    {
        OnClawed();
    }
}