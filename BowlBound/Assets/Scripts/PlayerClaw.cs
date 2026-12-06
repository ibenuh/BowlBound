
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerClaw : MonoBehaviour
{
    [Header("Claw Settings")]
    [SerializeField] private Vector2 hitboxSize = new Vector2(0.8f, 0.6f);
    [SerializeField] private Vector2 hitboxOffset = new Vector2(0.75f, 0.1f);
    [SerializeField] private float attackCooldown = 0.3f;
    [SerializeField] private LayerMask leverLayers;

    private PlayerMovement playerMovement;
    private AbilitySacrificeManager abilityManager;

    private float nextAttackTime;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        abilityManager = GetComponent<AbilitySacrificeManager>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            return;

        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (Time.time < nextAttackTime)
            return;

        if (abilityManager != null &&
            !abilityManager.CanUse(PlayerAbility.Claw))
            return;

        Attack();
    }

    private void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        int direction = playerMovement != null
            ? playerMovement.FacingDirection
            : 1;

        Vector2 attackPosition = (Vector2)transform.position +
            new Vector2(hitboxOffset.x * direction, hitboxOffset.y);

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            attackPosition,
            hitboxSize,
            0f,
            leverLayers
        );

        foreach (Collider2D hit in hits)
        {
            LeverController lever =
                hit.GetComponentInParent<LeverController>();

            if (lever != null)
                lever.TryActivate();
        }

        Debug.Log("Claw attack!");
    }

    private void OnDrawGizmosSelected()
    {
        int direction = 1;

        if (playerMovement != null)
            direction = playerMovement.FacingDirection;

        Vector2 position = (Vector2)transform.position +
            new Vector2(hitboxOffset.x * direction, hitboxOffset.y);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(position, hitboxSize);
    }
}
