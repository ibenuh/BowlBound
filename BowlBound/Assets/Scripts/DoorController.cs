
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private Collider2D doorCollider;
    [SerializeField] private SpriteRenderer doorRenderer;
    [SerializeField] private bool hideSpriteWhenOpen = true;

    private bool isOpen;

    private void Awake()
    {
        if (doorCollider == null)
            doorCollider = GetComponent<Collider2D>();

        if (doorRenderer == null)
            doorRenderer = GetComponent<SpriteRenderer>();
    }

    public void OpenDoor()
    {
        if (isOpen)
            return;

        isOpen = true;

        if (doorCollider != null)
            doorCollider.enabled = false;

        if (hideSpriteWhenOpen && doorRenderer != null)
            doorRenderer.enabled = false;

        Debug.Log("Door opened!");
    }

    public bool IsOpen()
    {
        return isOpen;
    }
}
