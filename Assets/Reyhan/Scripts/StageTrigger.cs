using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class StageTrigger : MonoBehaviour
{
    [Header("Stage Settings")]
    [SerializeField] private int stageNumber = 2;
    [SerializeField] private string stageName = "Higher Ground";
    [SerializeField] private bool isFinishLine = false;

    private bool isTriggered = false;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTriggered) return;

        if (other.CompareTag("Player"))
        {
            TriggerStage();
        }
    }

    public void TriggerStage()
    {
        if (isTriggered) return;
        isTriggered = true;

        if (StageManager.Instance == null)
        {
            Debug.LogWarning("[StageTrigger] StageManager not found in scene!");
            return;
        }

        if (isFinishLine)
        {
            StageManager.Instance.CompleteGame();
        }
        else
        {
            StageManager.Instance.EnterStage(stageNumber, stageName);
        }
    }

    [ContextMenu("Test: Trigger Stage")]
    private void TestTrigger()
    {
        TriggerStage();
    }
}