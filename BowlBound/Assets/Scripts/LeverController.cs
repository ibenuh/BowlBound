
using UnityEngine;

public class LeverController : MonoBehaviour
{
    [Header("Lever Settings")]
    [SerializeField] private DoorController connectedDoor;
    [SerializeField] private SpriteRenderer leverRenderer;
    [SerializeField] private Color activatedColor = Color.green;

    private bool isActivated;

    private void Awake()
    {
        if (leverRenderer == null)
            leverRenderer = GetComponent<SpriteRenderer>();
    }

    public void TryActivate()
    {
        if (isActivated)
            return;

        if (connectedDoor == null)
        {
            Debug.LogError("Connected Door belum diatur!", this);
            return;
        }

        isActivated = true;

        if (leverRenderer != null)
            leverRenderer.color = activatedColor;

        connectedDoor.OpenDoor();

        Debug.Log("Lever activated!");
    }
}
