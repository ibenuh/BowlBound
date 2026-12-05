using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KillZone : MonoBehaviour
{
    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("[KillZone] Player fell into KillZone!");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RespawnPlayer(other.gameObject);
            }
        }
    }
}