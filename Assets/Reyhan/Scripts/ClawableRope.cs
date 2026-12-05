using UnityEngine;

public class ClawableRope : MonoBehaviour, IClawable
{
    [Header("Target Platform")]
    [SerializeField] private Rigidbody2D suspendedPlatformRb;

    private bool isCut = false;

    private void Start()
    {
        // Keep the platform floating in place before the rope is cut
        if (suspendedPlatformRb != null)
        {
            suspendedPlatformRb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    public void OnClawed()
    {
        if (isCut) return;

        isCut = true;
        Debug.Log($"[ClawableRope] {gameObject.name} was cut!");

        // Drop the platform
        if (suspendedPlatformRb != null)
        {
            suspendedPlatformRb.bodyType = RigidbodyType2D.Dynamic;
            Debug.Log($"[ClawableRope] Platform '{suspendedPlatformRb.gameObject.name}' is now falling.");
        }
        else
        {
            Debug.LogWarning($"[ClawableRope] No Rigidbody2D assigned on {gameObject.name}!");
        }

        // Hide the rope
        gameObject.SetActive(false);
    }

    [ContextMenu("Test: Claw Rope")]
    private void TestClaw()
    {
        OnClawed();
    }
}