using UnityEngine;
using System.Collections;

public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    public float outOfBoundsY = -8f;   // Fall limit
    public float upperLimitY = 10f;    // Too high limit
    public float respawnDelay = 1f;    // Delay before respawn

    private Rigidbody2D rb;
    private bool isRespawning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Move player to respawn point at start
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
        }
    }

    void Update()
    {
        // If player falls too low or goes too high → respawn
        if (!isRespawning && (transform.position.y < outOfBoundsY || transform.position.y > upperLimitY))
        {
            StartRespawn();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isRespawning && collision.CompareTag("Hazard"))
        {
            StartRespawn();
        }
    }

    void StartRespawn()
    {
        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        isRespawning = true;

        // Optional: freeze player movement during delay
        rb.velocity = Vector2.zero;
        rb.simulated = false;

        yield return new WaitForSeconds(respawnDelay);

        // Teleport to respawn point
        transform.position = respawnPoint.position;

        // Re-enable physics
        rb.simulated = true;

        isRespawning = false;
    }
}
